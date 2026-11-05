using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Odemehub.Requests;
using Odemehub.Responses;

namespace Odemehub;

/// <summary>
/// How a message reaches the gateway and its answer comes back: signed with
/// one secret, sent under one key, and the answer checked against the same
/// secret. A team's client and a partner's client differ only in where their
/// endpoints sit and whose credentials they carry, so both send through this.
/// </summary>
internal sealed class Transport
{
    private static readonly HttpClient SharedHttp = new() { Timeout = System.Threading.Timeout.InfiniteTimeSpan };

    private readonly string _baseUrl;
    private readonly Func<string, string> _path;
    private readonly string _apiKey;
    private readonly TimeSpan _timeout;

    /// <param name="baseUrl">The address the application is served from.</param>
    /// <param name="path">The path of an endpoint as it is signed, with its leading slash.</param>
    /// <param name="apiKey">The key the requests are sent under.</param>
    /// <param name="apiSecret">The secret the requests are signed and the answers checked with.</param>
    /// <param name="timeout">How long a request may take.</param>
    /// <param name="http">The HTTP client the requests go through; left out, one shared client.</param>
    internal Transport(string baseUrl, Func<string, string> path, string apiKey, string apiSecret, TimeSpan timeout, HttpClient? http)
    {
        _baseUrl = baseUrl;
        _path = path;
        _apiKey = apiKey;
        _timeout = timeout;
        Http = http ?? SharedHttp;
        Signature = new Signature(apiSecret);
    }

    /// <summary>The HTTP client the requests go through.</summary>
    internal HttpClient Http { get; }

    /// <summary>The signature the requests are signed and the answers checked with.</summary>
    internal Signature Signature { get; }

    /// <summary>
    /// Sign what is being asked for, hand it to the gateway and read the answer
    /// back. The body is signed exactly as it is sent, byte for byte, so it is
    /// written once and used for both.
    /// </summary>
    internal async Task<JsonElement> SendAsync(Message message, CancellationToken cancellationToken)
    {
        var method = message.Method;
        var path = _path(message.Path);
        var body = Encoding.UTF8.GetBytes(message.ToBody().ToJsonString(Fields.Json));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        using var request = new HttpRequestMessage(new HttpMethod(method), _baseUrl.TrimEnd('/') + path);

        request.Content = new ByteArrayContent(body);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add(Options.ApiKeyHeader, _apiKey);
        request.Headers.Add(Signature.TimestampHeader, timestamp.ToString(CultureInfo.InvariantCulture));
        request.Headers.Add(Signature.Header, Signature.Sign(method, path, body, timestamp));

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);

        int status;
        byte[] payload;
        string? signature;
        string? signedAt;
        string? retryAfter;

        try
        {
            using var response = await Http.SendAsync(request, timeout.Token).ConfigureAwait(false);
            status = (int)response.StatusCode;
            payload = await response.Content.ReadAsByteArrayAsync(timeout.Token).ConfigureAwait(false);
            signature = Header(response, Signature.Header);
            signedAt = Header(response, Signature.TimestampHeader);
            retryAfter = Header(response, "Retry-After");
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TransportException("Ödeme geçidine ulaşılamadı: yanıt süresinde gelmedi.", exception);
        }
        catch (HttpRequestException exception)
        {
            throw new TransportException("Ödeme geçidine ulaşılamadı: " + exception.Message, exception);
        }

        return ReadAnswer(status, payload, method, path, signedAt, signature, retryAfter);
    }

    /// <summary>
    /// Read a body the signature has already vouched for.
    /// </summary>
    internal static JsonElement Decode(byte[] payload, int status)
    {
        return Parse(payload) ?? throw new UnexpectedResponseException($"Ödeme geçidi {status} durumuyla okunamayan bir yanıt döndü.", status);
    }

    /// <summary>
    /// A header of the answer, or nothing when it did not carry it.
    /// </summary>
    private static string? Header(HttpResponseMessage response, string name)
    {
        var value = response.Headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;

        return string.IsNullOrEmpty(value) ? null : value;
    }

    /// <summary>
    /// Read the answer. An outcome is answered with 200 and signed, however the
    /// payment itself turned out: a payment the provider declined is an
    /// outcome like any other and comes back rather than being thrown. The
    /// signature is checked over the method and the path of the request and
    /// the answer's own moment and body.
    /// </summary>
    /// <remarks>
    /// Anything else is a refusal — the request never became a payment — and
    /// the status says which kind: 401 credentials, 403 what the team may not
    /// do, 404 a record that is not the team's, 422 the fields, 429 too many
    /// requests in a minute. The gateway signs some of those too, but a
    /// signature does not make a refusal an outcome, so the status is read
    /// first.
    /// </remarks>
    private JsonElement ReadAnswer(int status, byte[] payload, string method, string path, string? signedAt, string? signature, string? retryAfter)
    {
        if (status == 200)
        {
            if (!Signature.Verify(method, path, payload, signedAt, signature))
            {
                throw new SignatureException("Yanıtın imzası doğrulanamadı; yanıt ödeme geçidinden gelmemiş olabilir.");
            }

            return Decode(payload, status);
        }

        var body = Parse(payload) ?? default;
        var result = body.Field("result");
        var message = RefusalMessage(body, result);

        throw status switch
        {
            401 => new AuthenticationException(message),
            403 => new ForbiddenException(message),
            404 => new NotFoundException(message),
            422 => new ValidationException(message, RefusalErrors(body, result)),
            429 => new RateLimitException(message, int.TryParse(retryAfter, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) ? seconds : null),
            _ => new UnexpectedResponseException(message, status),
        };
    }

    /// <summary>
    /// What a refusal says. The gateway answers in the one shape it answers
    /// everything in, so what went wrong is found under <c>result</c>.
    /// </summary>
    private static string RefusalMessage(JsonElement body, JsonElement result)
    {
        if (result.Field("message").ValueKind == JsonValueKind.String)
        {
            return result.Field("message").GetString()!;
        }

        if (body.Field("message").ValueKind == JsonValueKind.String)
        {
            return body.Field("message").GetString()!;
        }

        return "Ödeme geçidi isteği reddetti.";
    }

    /// <summary>
    /// Which fields a refusal is about, each with the reasons it was refused.
    /// </summary>
    private static IReadOnlyDictionary<string, IReadOnlyList<string>> RefusalErrors(JsonElement body, JsonElement result)
    {
        var errors = result.Field("errors").ValueKind == JsonValueKind.Object ? result.Field("errors") : body.Field("errors");
        var fields = new Dictionary<string, IReadOnlyList<string>>();

        if (errors.ValueKind == JsonValueKind.Object)
        {
            foreach (var field in errors.EnumerateObject())
            {
                fields[field.Name] = field.Value.ValueKind == JsonValueKind.Array
                    ? field.Value.EnumerateArray().Select(reason => reason.ToString()).ToArray()
                    : new[] { field.Value.ToString() };
            }
        }

        return fields;
    }

    private static JsonElement? Parse(byte[] payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);

            return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

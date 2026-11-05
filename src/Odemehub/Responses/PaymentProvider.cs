using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace Odemehub.Responses;

/// <summary>
/// A provider a payment account may be added for, with the settings it asks
/// for.
/// </summary>
public sealed record Provider
{
    internal Provider(JsonElement provider)
    {
        Id = Read.String(provider.Field("id"));
        Title = Read.String(provider.Field("title"));
        IsAlternative = Read.Bool(provider.Field("is_alternative"));
        Fields = Read.List(provider.Field("fields"), field => new ProviderField(field));
    }

    /// <summary>What the provider is named by when an account is added.</summary>
    public string Id { get; }

    public string Title { get; }

    /// <summary>Whether it is an alternative payment method rather than a virtual POS; one cannot be the team's default account.</summary>
    public bool IsAlternative { get; }

    /// <summary>The settings an account at the provider is added with; each is sent twice, the test one behind a <c>test_</c> prefix.</summary>
    public IReadOnlyList<ProviderField> Fields { get; }
}

/// <summary>
/// One setting a provider asks for.
/// </summary>
public sealed record ProviderField
{
    internal ProviderField(JsonElement field)
    {
        Key = Read.String(field.Field("key"));
        IsRequired = Read.Bool(field.Field("required"));
        Type = Read.String(field.Field("type"));
        Label = Read.String(field.Field("label"));
        Options = ReadOptions(field.Field("options"));
    }

    /// <summary>The key it is sent under in <c>Settings</c>, and again behind a <c>test_</c> prefix.</summary>
    public string Key { get; }

    /// <summary>Whether the environment the team works in needs it.</summary>
    public bool IsRequired { get; }

    /// <summary><c>text</c>, or <c>select</c> for one of <see cref="Options"/>.</summary>
    public string Type { get; }

    /// <summary>What the provider calls it, to show beside the input.</summary>
    public string Label { get; }

    /// <summary>The values a <c>select</c> takes, each with what to show for it; null for a field that takes any text.</summary>
    public IReadOnlyDictionary<string, string>? Options { get; }

    private static IReadOnlyDictionary<string, string>? ReadOptions(JsonElement options)
    {
        var values = new Dictionary<string, string>();

        switch (options.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var option in options.EnumerateObject())
                {
                    values[option.Name] = Read.String(option.Value);
                }

                return values;

            case JsonValueKind.Array:
                var index = 0;

                foreach (var option in options.EnumerateArray())
                {
                    values[(index++).ToString(CultureInfo.InvariantCulture)] = Read.String(option);
                }

                return values;

            default:
                return null;
        }
    }
}

/// <summary>
/// The providers a payment account may be added for.
/// </summary>
public sealed record ProviderList
{
    internal ProviderList(JsonElement body)
    {
        Result = new Result(body);
        Providers = Read.List(body.Field("providers"), provider => new Provider(provider));
    }

    public Result Result { get; }

    public IReadOnlyList<Provider> Providers { get; }
}

/// <summary>
/// A payment account of the team's: enough to name it again by its token, and
/// never its settings.
/// </summary>
public sealed record PaymentProvider
{
    internal PaymentProvider(JsonElement paymentProvider)
    {
        Token = Read.String(paymentProvider.Field("token"));
        Name = Read.String(paymentProvider.Field("name"));
        Provider = Read.String(paymentProvider.Field("provider"));
        IsDefault = Read.Bool(paymentProvider.Field("is_default"));
        CreatedAt = Read.NonEmptyString(paymentProvider.Field("created_at"));
    }

    /// <summary>The account's token in the gateway, which a payment names it by as <c>PaymentProviderToken</c>.</summary>
    public string Token { get; }

    public string Name { get; }

    /// <summary>The provider's id, as <c>RetrieveProvidersAsync</c> lists it.</summary>
    public string Provider { get; }

    /// <summary>Whether a payment that names no account goes through this one.</summary>
    public bool IsDefault { get; }

    public string? CreatedAt { get; }
}

/// <summary>
/// A payment account added or changed.
/// </summary>
public sealed record PaymentProviderDetails
{
    internal PaymentProviderDetails(JsonElement body)
    {
        Result = new Result(body);
        PaymentProvider = new PaymentProvider(body.Field("payment_provider"));
    }

    public Result Result { get; }

    /// <summary>The account as it now stands.</summary>
    public PaymentProvider PaymentProvider { get; }
}

/// <summary>
/// The team's payment accounts asked after, oldest first, all in one answer;
/// an empty list when nothing matched.
/// </summary>
public sealed record PaymentProviderList
{
    internal PaymentProviderList(JsonElement body)
    {
        Result = new Result(body);
        PaymentProviders = Read.List(body.Field("payment_providers"), entry => new PaymentProvider(entry));
    }

    public Result Result { get; }

    public IReadOnlyList<PaymentProvider> PaymentProviders { get; }
}

/// <summary>
/// A payment account removed.
/// </summary>
public sealed record DeletedPaymentProvider
{
    internal DeletedPaymentProvider(JsonElement body)
    {
        Result = new Result(body);
        PaymentProviderToken = Read.String(body.Field("payment_provider").Field("token"));
    }

    public Result Result { get; }

    /// <summary>The token of the account that was removed.</summary>
    public string PaymentProviderToken { get; }
}

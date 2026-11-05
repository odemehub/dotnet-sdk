using System.Collections.Generic;
using System.Text.Json;

namespace Odemehub.Responses;

/// <summary>
/// An address the gateway posts the team's webhooks to.
/// </summary>
public sealed record WebhookEndpoint
{
    internal WebhookEndpoint(JsonElement webhookEndpoint)
    {
        Token = Read.NonEmptyString(webhookEndpoint.Field("token"));
        Url = Read.String(webhookEndpoint.Field("url"));
        Events = Read.List(webhookEndpoint.Field("events"), Read.String);
        IsActive = Read.Bool(webhookEndpoint.Field("is_active"));
        CreatedAt = Read.NonEmptyString(webhookEndpoint.Field("created_at"));
    }

    /// <summary>The address's token in the gateway, which it is changed and taken away by.</summary>
    public string? Token { get; }

    public string Url { get; }

    /// <summary>The events it hears; see <see cref="Enums.WebhookEvent"/>.</summary>
    public IReadOnlyList<string> Events { get; }

    /// <summary>Whether webhooks are posted to it.</summary>
    public bool IsActive { get; }

    public string? CreatedAt { get; }
}

/// <summary>
/// A webhook address put down or changed.
/// </summary>
public sealed record WebhookEndpointDetails
{
    internal WebhookEndpointDetails(JsonElement body)
    {
        Result = new Result(body);
        WebhookEndpoint = new WebhookEndpoint(body.Field("webhook_endpoint"));
    }

    public Result Result { get; }

    /// <summary>The address as it now stands.</summary>
    public WebhookEndpoint WebhookEndpoint { get; }
}

/// <summary>
/// The team's webhook addresses asked after, oldest first, all in one answer; an empty list
/// when nothing matched.
/// </summary>
public sealed record WebhookEndpointList
{
    internal WebhookEndpointList(JsonElement body)
    {
        Result = new Result(body);
        WebhookEndpoints = Read.List(body.Field("webhook_endpoints"), entry => new WebhookEndpoint(entry));
    }

    public Result Result { get; }

    public IReadOnlyList<WebhookEndpoint> WebhookEndpoints { get; }
}

/// <summary>
/// A webhook address taken away.
/// </summary>
public sealed record DeletedWebhookEndpoint
{
    internal DeletedWebhookEndpoint(JsonElement body)
    {
        Result = new Result(body);
        WebhookEndpointToken = Read.String(body.Field("webhook_endpoint").Field("token"));
    }

    public Result Result { get; }

    /// <summary>The token of the address that was taken away.</summary>
    public string WebhookEndpointToken { get; }
}

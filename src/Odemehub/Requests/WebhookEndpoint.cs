using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Odemehub.Requests;

/// <summary>
/// An address the gateway posts webhooks to, the way the panel's Webhook page
/// puts one down: the events it hears, and whether it is on. What is sent there
/// is signed with the team's own secret, as every webhook is. Open only to a
/// team a partner opened.
/// </summary>
public sealed class CreateWebhookEndpoint : Message
{
    /// <summary>An http or https address reachable from the internet; a team puts an address down once.</summary>
    public required string Url { get; init; }

    /// <summary>The events it hears, at least one; see <see cref="Enums.WebhookEvent"/>.</summary>
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>Whether it is on. Left out, on.</summary>
    public bool? IsActive { get; init; }

    internal override string Path => "create-webhook-endpoint";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("webhook_endpoint", Fields.Said(
            ("url", Url),
            ("events", Fields.List(Events)),
            ("is_active", IsActive))));
    }
}

/// <summary>
/// The team's webhook addresses asked after: the ones named by their tokens,
/// or every one of them when none is named, oldest first and all in one answer. Open only to a
/// team a partner opened.
/// </summary>
public sealed class RetrieveWebhookEndpoints : Message
{
    /// <summary>The addresses' tokens in the gateway, at most fifty. Left out, every address of the team's.</summary>
    public IReadOnlyList<string>? Tokens { get; init; }

    internal override string Path => "retrieve-webhook-endpoints";

    internal override JsonObject ToBody()
    {
        return Fields.Said(("tokens", Fields.List(Tokens)));
    }
}

/// <summary>
/// A change to a webhook address, named by its token in the address and again
/// in the body. Only what is sent is written; events sent replace every event
/// it heard. Open only to a team a partner opened.
/// </summary>
public sealed class UpdateWebhookEndpoint : Message
{
    /// <summary>The address's token in the gateway.</summary>
    public required string Token { get; init; }

    public string? Url { get; init; }

    /// <summary>Sent, they replace every event it heard; at least one.</summary>
    public IReadOnlyList<string>? Events { get; init; }

    public bool? IsActive { get; init; }

    internal override string Path => $"update-webhook-endpoint/{Token}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(
            ("token", Token),
            ("webhook_endpoint", Fields.Said(
                ("url", Url),
                ("events", Fields.List(Events)),
                ("is_active", IsActive))));
    }
}

/// <summary>
/// A webhook address to be taken away, named by its token in the address and
/// again in the body. Open only to a team a partner opened.
/// </summary>
public sealed class DeleteWebhookEndpoint : Message
{
    /// <summary>The address's token in the gateway.</summary>
    public required string Token { get; init; }

    internal override string Path => $"delete-webhook-endpoint/{Token}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("token", Token));
    }
}

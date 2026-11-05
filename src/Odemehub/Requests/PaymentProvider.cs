using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Odemehub.Requests;

/// <summary>
/// The providers a payment account may be added for, each with the settings
/// it asks for. Nothing is sent but the signature. Open only to a team a
/// partner opened.
/// </summary>
public sealed class RetrieveProviders : Message
{
    internal override string Path => "retrieve-providers";

    internal override JsonObject ToBody()
    {
        return Fields.Of();
    }
}

/// <summary>
/// A payment account added the way Ödeme Hesapları adds one: for the provider
/// named, with the settings of the environment the team works in, the other's
/// left for later. Whether the provider takes the settings is not asked here.
/// An added account is named by the token the gateway gives it from then on,
/// which a payment names it by as <c>PaymentProviderToken</c>. Open only to a
/// team a partner opened.
/// </summary>
/// <remarks>
/// A team keeps as many accounts as ödemehub lets it; one more is turned down
/// (422). The settings never come back in any answer.
/// </remarks>
public sealed class CreatePaymentProvider : Message
{
    /// <summary>The provider's id, as <see cref="RetrieveProviders"/> lists it.</summary>
    public required string Provider { get; init; }

    /// <summary>What the account is called in the panel and the listing.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// The settings the provider asks for, keyed the way
    /// <see cref="RetrieveProviders"/> lists them: every key twice, the test one
    /// behind a <c>test_</c> prefix. Only the environment the team works in has
    /// to be filled in.
    /// </summary>
    public IReadOnlyDictionary<string, string>? Settings { get; init; }

    internal override string Path => "create-payment-provider";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("payment_provider", Fields.Said(
            ("provider", Provider),
            ("name", Name),
            ("settings", Fields.Map(Settings)))));
    }
}

/// <summary>
/// The team's payment accounts asked after: the ones named by their tokens, or
/// every one of them when none is named, oldest first and all in one answer.
/// Open only to a team a partner opened.
/// </summary>
public sealed class RetrievePaymentProviders : Message
{
    /// <summary>The accounts' tokens in the gateway, at most fifty. Left out, every account of the team's.</summary>
    public IReadOnlyList<string>? Tokens { get; init; }

    internal override string Path => "retrieve-payment-providers";

    internal override JsonObject ToBody()
    {
        return Fields.Said(("tokens", Fields.List(Tokens)));
    }
}

/// <summary>
/// A change to a payment account, named by its token in the address and again
/// in the body: its name, the settings given, the rest staying as they are, or
/// its being made the team's default. The provider it was added for does not
/// change. Open only to a team a partner opened.
/// </summary>
public sealed class UpdatePaymentProvider : Message
{
    /// <summary>The account's token in the gateway.</summary>
    public required string Token { get; init; }

    public string? Name { get; init; }

    /// <summary>Only the settings to replace, keyed the way <see cref="RetrieveProviders"/> lists them.</summary>
    public IReadOnlyDictionary<string, string>? Settings { get; init; }

    /// <summary>
    /// True makes the account the team's default, in place of the one that was;
    /// an account is only ever made the default, never unmade. An alternative
    /// payment method cannot be the default (422). Left out, not sent.
    /// </summary>
    public bool? IsDefault { get; init; }

    internal override string Path => $"update-payment-provider/{Token}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(
            ("token", Token),
            ("payment_provider", Fields.Said(
                ("name", Name),
                ("settings", Fields.Map(Settings)),
                ("is_default", IsDefault))));
    }
}

/// <summary>
/// A payment account to be removed, named by its token in the address and
/// again in the body. One a Gate rule still sends payments to is not removed
/// (422). Open only to a team a partner opened.
/// </summary>
public sealed class DeletePaymentProvider : Message
{
    /// <summary>The account's token in the gateway.</summary>
    public required string Token { get; init; }

    internal override string Path => $"delete-payment-provider/{Token}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("token", Token));
    }
}

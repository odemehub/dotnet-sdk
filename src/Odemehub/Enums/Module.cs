namespace Odemehub.Enums;

/// <summary>
/// A part of the gateway a team may use, as the partner endpoints write it in
/// <see cref="Responses.PartnerTeam.Modules"/> and take it in
/// <see cref="Requests.CreateTeam.Modules"/> and
/// <see cref="Requests.UpdateTeamModules.Modules"/>.
/// </summary>
/// <remarks>
/// Kept as strings rather than an enum, like <see cref="WebhookEvent"/>: a
/// module this version does not know still compares as the text it is.
/// <see cref="CustomDomain"/> and <see cref="ShopifyPos"/> are switched by
/// ödemehub alone; they may show in an answer, and a request naming them is
/// turned down (422).
/// </remarks>
public static class Module
{
    public const string Api = "api";
    public const string Orders = "orders";
    public const string Subscription = "subscription";
    public const string PaymentLinks = "payment_links";
    public const string SavedCards = "saved_cards";
    public const string BankTransactions = "bank_transactions";
    public const string Pos = "pos";
    public const string CustomDomain = "custom_domain";
    public const string ShopifyPos = "shopify_pos";
}

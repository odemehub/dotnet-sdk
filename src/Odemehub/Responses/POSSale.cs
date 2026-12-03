using System.Collections.Generic;
using System.Text.Json;
using Odemehub.Enums;

namespace Odemehub.Responses;

/// <summary>
/// A sale rung up on one of the team's POS devices, whether the merchant sent
/// it through the gateway or it came from Shopify POS: where it stands, what
/// was sold, how it was paid and the receipt the device printed.
/// </summary>
public sealed record POSSale
{
    internal POSSale(JsonElement posSale)
    {
        var shopifyOrder = posSale.Field("shopify_order");

        Token = Read.String(posSale.Field("token"));
        Reference = Read.NonEmptyString(posSale.Field("reference"));
        ShopifyOrder = shopifyOrder.ValueKind == JsonValueKind.Object ? new ShopifyOrder(shopifyOrder) : null;
        Status = Read.Enum<POSSaleStatus>(posSale.Field("status"));
        Amount = Read.String(posSale.Field("amount"));
        Currency = Read.Enum<Currency>(posSale.Field("currency"));
        PaymentType = Read.Enum<POSPaymentType>(posSale.Field("payment_type"));
        Payments = Read.List(posSale.Field("payments"), payment => new POSSalePayment(payment));
        Items = Read.List(posSale.Field("items"), item => new POSSaleItem(item));
        POSDevice = new POSSaleDevice(posSale.Field("pos_device"));
        ReceiptNo = Read.NonEmptyString(posSale.Field("receipt_no"));
        AuthorizationCode = Read.NonEmptyString(posSale.Field("authorization_code"));
        ErrorCode = Read.NonEmptyString(posSale.Field("error_code"));
        ErrorMessage = Read.NonEmptyString(posSale.Field("error_message"));
        IsTest = Read.Bool(posSale.Field("is_test"));
        CompletedAt = Read.NonEmptyString(posSale.Field("completed_at"));
        CreatedAt = Read.NonEmptyString(posSale.Field("created_at"));
    }

    /// <summary>The sale's token in the gateway; name it to ask after or cancel it later.</summary>
    public string Token { get; }

    /// <summary>The merchant's own reference for the sale; null for a Shopify POS sale.</summary>
    public string? Reference { get; }

    /// <summary>The Shopify order the sale was rung up for; null for a sale sent through the gateway.</summary>
    public ShopifyOrder? ShopifyOrder { get; }

    public POSSaleStatus Status { get; }

    /// <summary>What the lines come to, their discounts taken off, as digits with the kurus behind a point.</summary>
    public string Amount { get; }

    public Currency Currency { get; }

    public POSPaymentType PaymentType { get; }

    /// <summary>How the sale was paid, a part at a time; the cash part first on a split sale.</summary>
    public IReadOnlyList<POSSalePayment> Payments { get; }

    /// <summary>The lines the receipt is printed with.</summary>
    public IReadOnlyList<POSSaleItem> Items { get; }

    /// <summary>The device the sale was sent to.</summary>
    public POSSaleDevice POSDevice { get; }

    /// <summary>The number of the receipt the device printed; null until it has.</summary>
    public string? ReceiptNo { get; }

    /// <summary>The bank's authorization code for a card sale; null until the card is taken.</summary>
    public string? AuthorizationCode { get; }

    /// <summary>The device's code for why the sale stopped, e.g. <c>ERR_NO_PAPER</c>; null when nothing went wrong.</summary>
    public string? ErrorCode { get; }

    /// <summary>Why the sale stopped, in words; null when nothing went wrong.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Whether it was rung up in the test environment.</summary>
    public bool IsTest { get; }

    /// <summary>When the sale was done, ISO 8601 UTC; null until it is.</summary>
    public string? CompletedAt { get; }

    public string? CreatedAt { get; }
}

/// <summary>
/// One part of how a POS sale was paid: cash, or a card.
/// </summary>
public sealed record POSSalePayment
{
    internal POSSalePayment(JsonElement payment)
    {
        Type = Read.Enum<POSPaymentType>(payment.Field("type"));
        Amount = Read.String(payment.Field("amount"));
        AuthorizationCode = Read.NonEmptyString(payment.Field("authorization_code"));
        PaidAt = Read.NonEmptyString(payment.Field("paid_at"));
        CancelledAt = Read.NonEmptyString(payment.Field("cancelled_at"));
    }

    /// <summary><c>Cash</c> or <c>Card</c>.</summary>
    public POSPaymentType Type { get; }

    public string Amount { get; }

    /// <summary>The bank's authorization code for a card part; null for cash, or until it is taken.</summary>
    public string? AuthorizationCode { get; }

    /// <summary>When the part was paid, ISO 8601 UTC; null until it is.</summary>
    public string? PaidAt { get; }

    /// <summary>When the part was given back, ISO 8601 UTC; null unless it was.</summary>
    public string? CancelledAt { get; }
}

/// <summary>
/// One line of a POS sale, as the receipt is printed with it.
/// </summary>
public sealed record POSSaleItem
{
    internal POSSaleItem(JsonElement item)
    {
        Name = Read.String(item.Field("name"));
        Quantity = Read.Int(item.Field("quantity"));
        UnitAmount = Read.String(item.Field("unit_amount"));
        TaxRate = Read.Int(item.Field("tax_rate"));
        DiscountAmount = Read.OptionalString(item.Field("discount_amount"));
    }

    /// <summary>The name as the receipt prints it, at most 40 letters.</summary>
    public string Name { get; }

    public int Quantity { get; }

    /// <summary>The price of one, tax included, as digits with the kurus behind a point.</summary>
    public string UnitAmount { get; }

    /// <summary>The tax inside the price, as a percentage: 0, 1, 10 or 20.</summary>
    public int TaxRate { get; }

    /// <summary>The discount taken off the whole line; null when there is none.</summary>
    public string? DiscountAmount { get; }
}

/// <summary>
/// The POS device a sale was sent to.
/// </summary>
public sealed record POSSaleDevice
{
    internal POSSaleDevice(JsonElement posDevice)
    {
        Token = Read.String(posDevice.Field("token"));
        Name = Read.String(posDevice.Field("name"));
    }

    /// <summary>The device's token, which a sale is sent to it by.</summary>
    public string Token { get; }

    /// <summary>What the device is called in the panel.</summary>
    public string Name { get; }
}

/// <summary>
/// The Shopify order a Shopify POS sale was rung up for.
/// </summary>
public sealed record ShopifyOrder
{
    internal ShopifyOrder(JsonElement order)
    {
        Id = Read.String(order.Field("id"));
        Name = Read.String(order.Field("name"));
    }

    /// <summary>The order's id in Shopify.</summary>
    public string Id { get; }

    /// <summary>The order's name in Shopify, e.g. <c>#1001</c>.</summary>
    public string Name { get; }
}

/// <summary>
/// A POS sale sent or cancelled.
/// </summary>
public sealed record POSSaleDetails
{
    internal POSSaleDetails(JsonElement body)
    {
        var posSale = body.Field("pos_sale");

        Result = new Result(body);
        POSSale = posSale.ValueKind == JsonValueKind.Object ? new POSSale(posSale) : null;
    }

    /// <summary>Not successful when the device refused to cancel; the message says why and the sale is unchanged.</summary>
    public Result Result { get; }

    /// <summary>The sale as it now stands.</summary>
    public POSSale? POSSale { get; }
}

/// <summary>
/// POS sales asked after, Shopify POS sales among them. The answer is always a
/// list, oldest first, and an empty one when nothing matched. The days are the
/// ones the gateway used, when the sales were asked for by the days they were
/// made on: the ones asked for, or the last seven when none were.
/// </summary>
public sealed record POSSaleList
{
    internal POSSaleList(JsonElement body)
    {
        Result = new Result(body);
        CreatedFrom = Read.NonEmptyString(body.Field("created_from"));
        CreatedTo = Read.NonEmptyString(body.Field("created_to"));
        Pagination = Pagination.Of(body.Field("pagination"));
        POSSales = Read.List(body.Field("pos_sales"), entry => new POSSale(entry));
    }

    public Result Result { get; }

    /// <summary>The first day listed, as <c>YYYY-MM-DD</c> in the team's timezone; null when they were asked for by token or reference.</summary>
    public string? CreatedFrom { get; }

    /// <summary>The last day listed, the same way.</summary>
    public string? CreatedTo { get; }

    /// <summary>Where this page stands among every record that matched; the gateway always says it, null only for an answer that leaves it out.</summary>
    public Pagination? Pagination { get; }

    public IReadOnlyList<POSSale> POSSales { get; }
}

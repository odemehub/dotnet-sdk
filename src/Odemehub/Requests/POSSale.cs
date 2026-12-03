using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Odemehub.Enums;

namespace Odemehub.Requests;

/// <summary>
/// A sale sent to one of the team's POS devices, rung up under the merchant's
/// own reference: the lines the receipt is printed with and how the customer
/// pays. The sale comes to what its lines come to; no amount is sent. The
/// answer comes at once, the sale queued, and the device waits up to a minute
/// for the card; ask after it with <see cref="RetrievePOSSales"/>.
/// </summary>
/// <remarks>
/// A reference is rung up once, so a call sent again (a timeout, a retry)
/// never charges the customer twice. A sale still running or completed comes
/// back as it is; one that stopped partway on its device is carried on there,
/// and the body has to say the same as before; one that failed leaving nothing
/// behind, or was cancelled, starts over with what is sent now. One that left
/// a half document on the device is turned down (422) until it is cancelled
/// with <see cref="CancelPOSSale"/>. Devices are added in the panel only.
/// </remarks>
public sealed class CreatePOSSale : Message
{
    /// <summary>The merchant's own reference for the sale, at most 64 of <c>A-Z a-z 0-9 . _ -</c>.</summary>
    public required string Reference { get; init; }

    /// <summary><c>Cash</c>, <c>Card</c>, or <c>Split</c> into <see cref="Payments"/>.</summary>
    public required POSPaymentType PaymentType { get; init; }

    /// <summary>What is sold; at least one line, at most a hundred.</summary>
    public required IReadOnlyList<POSSaleItem> Items { get; init; }

    /// <summary>The device the sale goes to. Left out, the team's default device.</summary>
    public string? POSDeviceToken { get; init; }

    /// <summary>Only <c>TRY</c>. Left out, Turkish lira.</summary>
    public Currency? Currency { get; init; }

    /// <summary>
    /// The parts of a <c>Split</c> sale, sent only then: two to six, at most
    /// one cash and one to five cards, adding up to the sale.
    /// </summary>
    public IReadOnlyList<POSSalePayment>? Payments { get; init; }

    internal override string Path => "create-pos-sale";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("pos_sale", Fields.Said(
            ("reference", Reference),
            ("pos_device_token", POSDeviceToken),
            ("currency", Wire.Of(Currency)),
            ("payment_type", Wire.Of<POSPaymentType>(PaymentType)),
            ("payments", Payments is null ? null : new JsonArray(Payments.Select(payment => (JsonNode)payment.ToBody()).ToArray())),
            ("items", new JsonArray(Items.Select(item => (JsonNode)item.ToBody()).ToArray())))));
    }
}

/// <summary>
/// One line of a POS sale, as the fiscal receipt prints it. The unit price
/// includes the tax.
/// </summary>
public sealed class POSSaleItem
{
    /// <summary>At most 255; the receipt prints the first 40.</summary>
    public required string Name { get; init; }

    /// <summary>1 to 9999.</summary>
    public required int Quantity { get; init; }

    /// <summary>The price of one, tax included, as digits with the kurus behind a point: "50.00".</summary>
    public required string UnitAmount { get; init; }

    /// <summary>The tax inside the price, as a percentage: 0, 1, 10 or 20.</summary>
    public required int TaxRate { get; init; }

    /// <summary>A discount taken off the whole line, the same way; less than what the line comes to.</summary>
    public string? DiscountAmount { get; init; }

    internal JsonObject ToBody()
    {
        return Fields.Said(
            ("name", Name),
            ("quantity", Quantity),
            ("unit_amount", UnitAmount),
            ("tax_rate", TaxRate),
            ("discount_amount", DiscountAmount));
    }
}

/// <summary>
/// One part of a split POS sale: cash or a card, and how much of the sale it
/// pays.
/// </summary>
public sealed class POSSalePayment
{
    /// <summary><c>Cash</c> or <c>Card</c>.</summary>
    public required POSPaymentType Type { get; init; }

    /// <summary>As digits with the kurus behind a point: "250.00".</summary>
    public required string Amount { get; init; }

    internal JsonObject ToBody()
    {
        return Fields.Said(
            ("type", Wire.Of<POSPaymentType>(Type)),
            ("amount", Amount));
    }
}

/// <summary>
/// POS sales asked after: one by its token, the ones sent under the merchant's
/// own reference, or the ones made between two days. Shopify POS sales rung up
/// on the team's devices are listed too; they carry no reference.
/// </summary>
public sealed class RetrievePOSSales : Retrieve
{
    internal override string Path => "retrieve-pos-sales";
}

/// <summary>
/// Giving up on a sale that failed, named by its token in the address and
/// again in the body. Only a sale sent through the gateway (a Shopify POS sale
/// is cancelled from Shopify POS), and only a failed one. The device may
/// refuse the step: the answer then says why and the sale stays as it was. A
/// split sale gives its cards back one call at a time: call again while it is
/// still <c>failed</c>, until it is <c>cancelled</c>.
/// </summary>
public sealed class CancelPOSSale : Message
{
    /// <summary>The sale's token in the gateway.</summary>
    public required string Token { get; init; }

    internal override string Path => $"cancel-pos-sale/{Token}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("token", Token));
    }
}

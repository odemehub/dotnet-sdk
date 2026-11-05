using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Odemehub.Requests;

/// <summary>
/// A change to the team itself: its name, or the timezone its days are counted
/// in. Only what is sent is written. Open only to a team a partner opened.
/// </summary>
public sealed class UpdateTeam : Message
{
    public string? Name { get; init; }

    /// <summary>An IANA timezone, e.g. <c>Europe/Istanbul</c>.</summary>
    public string? Timezone { get; init; }

    internal override string Path => "update-team";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("team", Fields.Said(
            ("name", Name),
            ("timezone", Timezone))));
    }
}

/// <summary>
/// How the team's checkout page is dressed. Nothing is sent but the signature.
/// Open only to a team a partner opened.
/// </summary>
public sealed class RetrieveCheckoutDesign : Message
{
    internal override string Path => "retrieve-checkout-design";

    internal override JsonObject ToBody()
    {
        return Fields.Of();
    }
}

/// <summary>
/// A change to how the team's checkout page is dressed; every payer sees it
/// from the next page they open. Only what is sent is written; a team that has
/// never saved a design gets one, with what was not sent at its defaults. The
/// values the gateway takes for the kinds are given as they are written, e.g.
/// <c>layout</c> <c>standard</c> or <c>card</c>. Open only to a team a partner
/// opened.
/// </summary>
public sealed class UpdateCheckoutDesign : Message
{
    /// <summary>The address <see cref="CreateLogo"/> answered with. To take the logo off, name <c>logo</c> in <see cref="Clear"/>.</summary>
    public string? Logo { get; init; }

    /// <summary><c>standard</c> or <c>card</c>.</summary>
    public string? Layout { get; init; }

    /// <summary>Whether the summary and the form swap sides.</summary>
    public bool? IsReversed { get; init; }

    /// <summary>A colour as <c>#rrggbb</c>.</summary>
    public string? SummaryColor { get; init; }

    /// <summary>A colour as <c>#rrggbb</c>.</summary>
    public string? AccentColor { get; init; }

    /// <summary>The font, e.g. <c>default</c>, <c>inter</c>, <c>roboto</c>.</summary>
    public string? Font { get; init; }

    /// <summary><c>rounded</c>, <c>rectangular</c> or <c>pill</c>.</summary>
    public string? FormStyle { get; init; }

    public bool? TakesCoupons { get; init; }

    public bool? OffersShippingMethods { get; init; }

    /// <summary>What the pay button says: <c>auto</c>, <c>pay</c>, <c>book</c>, <c>donate</c> or <c>subscribe</c>.</summary>
    public string? SubmitType { get; init; }

    /// <summary><c>list</c> or <c>tabs</c>.</summary>
    public string? PaymentMethodStyle { get; init; }

    public bool? RequiresTerms { get; init; }

    /// <summary>An http or https address. To take it off, name <c>terms_url</c> in <see cref="Clear"/>.</summary>
    public string? TermsUrl { get; init; }

    public bool? TakesCompany { get; init; }

    /// <summary>
    /// Fields to set to nothing, by their names in the body: <c>logo</c>,
    /// <c>terms_url</c>.
    /// </summary>
    public IReadOnlyList<string>? Clear { get; init; }

    internal override string Path => "update-checkout-design";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("checkout_design", CheckoutMessage.Cleared(Fields.Said(
            ("logo", Logo),
            ("layout", Layout),
            ("is_reversed", IsReversed),
            ("summary_color", SummaryColor),
            ("accent_color", AccentColor),
            ("font", Font),
            ("form_style", FormStyle),
            ("takes_coupons", TakesCoupons),
            ("offers_shipping_methods", OffersShippingMethods),
            ("submit_type", SubmitType),
            ("payment_method_style", PaymentMethodStyle),
            ("requires_terms", RequiresTerms),
            ("terms_url", TermsUrl),
            ("takes_company", TakesCompany)), Clear)));
    }
}

/// <summary>
/// A logo to be kept for the team's checkout: a JPG, PNG or WEBP picture of at
/// most 2 MB and 3000 pixels a side, as base64. The answer is the address it is
/// kept at, which <see cref="UpdateCheckoutDesign.Logo"/> then names. Open only
/// to a team a partner opened.
/// </summary>
public sealed class CreateLogo : Message
{
    /// <summary>The picture as base64, bare or as a data address (<c>data:image/png;base64,...</c>).</summary>
    public required string Content { get; init; }

    internal override string Path => "create-logo";

    /// <summary>
    /// A logo from the picture's own bytes, e.g. <c>File.ReadAllBytes("logo.png")</c>.
    /// </summary>
    public static CreateLogo FromBytes(byte[] picture)
    {
        return new CreateLogo { Content = Convert.ToBase64String(picture) };
    }

    internal override JsonObject ToBody()
    {
        return Fields.Of(("logo", Fields.Of(("content", Content))));
    }
}

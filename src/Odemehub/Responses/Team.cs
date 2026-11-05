using System.Text.Json;

namespace Odemehub.Responses;

/// <summary>
/// The team itself, as its own gateway tells of it.
/// </summary>
public sealed record Team
{
    internal Team(JsonElement team)
    {
        Slug = Read.String(team.Field("slug"));
        Name = Read.String(team.Field("name"));
        Timezone = Read.String(team.Field("timezone"));
    }

    /// <summary>The team's ten-digit number, the one in its gateway's address.</summary>
    public string Slug { get; }

    public string Name { get; }

    /// <summary>The IANA timezone its days are counted in, e.g. <c>Europe/Istanbul</c>.</summary>
    public string Timezone { get; }
}

/// <summary>
/// The team as it stands after a change.
/// </summary>
public sealed record TeamDetails
{
    internal TeamDetails(JsonElement body)
    {
        Result = new Result(body);
        Team = new Team(body.Field("team"));
    }

    public Result Result { get; }

    public Team Team { get; }
}

/// <summary>
/// How the team's checkout page is dressed. The kinds are left as the gateway
/// writes them, e.g. <see cref="Layout"/> <c>standard</c> or <c>card</c>.
/// </summary>
public sealed record CheckoutDesign
{
    internal CheckoutDesign(JsonElement checkoutDesign)
    {
        Logo = Read.NonEmptyString(checkoutDesign.Field("logo"));
        Layout = Read.String(checkoutDesign.Field("layout"));
        IsReversed = Read.Bool(checkoutDesign.Field("is_reversed"));
        SummaryColor = Read.String(checkoutDesign.Field("summary_color"));
        AccentColor = Read.String(checkoutDesign.Field("accent_color"));
        Font = Read.String(checkoutDesign.Field("font"));
        FormStyle = Read.String(checkoutDesign.Field("form_style"));
        TakesCoupons = Read.Bool(checkoutDesign.Field("takes_coupons"));
        OffersShippingMethods = Read.Bool(checkoutDesign.Field("offers_shipping_methods"));
        SubmitType = Read.String(checkoutDesign.Field("submit_type"));
        PaymentMethodStyle = Read.String(checkoutDesign.Field("payment_method_style"));
        RequiresTerms = Read.Bool(checkoutDesign.Field("requires_terms"));
        TermsUrl = Read.NonEmptyString(checkoutDesign.Field("terms_url"));
        TakesCompany = Read.Bool(checkoutDesign.Field("takes_company"));
    }

    /// <summary>The logo's address; null when the page has none.</summary>
    public string? Logo { get; }

    /// <summary><c>standard</c> or <c>card</c>.</summary>
    public string Layout { get; }

    /// <summary>Whether the summary and the form swap sides.</summary>
    public bool IsReversed { get; }

    /// <summary>A colour as <c>#rrggbb</c>.</summary>
    public string SummaryColor { get; }

    /// <summary>A colour as <c>#rrggbb</c>.</summary>
    public string AccentColor { get; }

    /// <summary>The font, e.g. <c>default</c>, <c>inter</c>, <c>roboto</c>.</summary>
    public string Font { get; }

    /// <summary><c>rounded</c>, <c>rectangular</c> or <c>pill</c>.</summary>
    public string FormStyle { get; }

    public bool TakesCoupons { get; }

    public bool OffersShippingMethods { get; }

    /// <summary>What the pay button says: <c>auto</c>, <c>pay</c>, <c>book</c>, <c>donate</c> or <c>subscribe</c>.</summary>
    public string SubmitType { get; }

    /// <summary><c>list</c> or <c>tabs</c>.</summary>
    public string PaymentMethodStyle { get; }

    public bool RequiresTerms { get; }

    /// <summary>The terms' address; null when none is set.</summary>
    public string? TermsUrl { get; }

    public bool TakesCompany { get; }
}

/// <summary>
/// How the team's checkout page is dressed, asked after or changed.
/// </summary>
public sealed record CheckoutDesignDetails
{
    internal CheckoutDesignDetails(JsonElement body)
    {
        Result = new Result(body);
        CheckoutDesign = new CheckoutDesign(body.Field("checkout_design"));
    }

    public Result Result { get; }

    public CheckoutDesign CheckoutDesign { get; }
}

/// <summary>
/// A logo kept for the team's checkout.
/// </summary>
public sealed record LogoDetails
{
    internal LogoDetails(JsonElement body)
    {
        Result = new Result(body);
        Url = Read.String(body.Field("logo").Field("url"));
    }

    public Result Result { get; }

    /// <summary>The address the logo is kept at; send it as <c>UpdateCheckoutDesign.Logo</c>.</summary>
    public string Url { get; }
}

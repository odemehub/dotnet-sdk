using System.Collections.Generic;
using System.Text.Json;

namespace Odemehub.Responses;

/// <summary>
/// A team a partner opened, with everything its app needs to reach the team's
/// own gateway: the address, whether payments there are test ones, and the
/// team's credentials. <see cref="PartnerClient.TeamClient"/> builds a client
/// from it.
/// </summary>
/// <remarks>
/// The secret is kept out of <see cref="ToString"/>, so a team written to a log
/// does not give it away.
/// </remarks>
public sealed record PartnerTeam
{
    internal PartnerTeam(JsonElement team)
    {
        Slug = Read.String(team.Field("slug"));
        Name = Read.String(team.Field("name"));
        Timezone = Read.String(team.Field("timezone"));
        IsTest = Read.Bool(team.Field("is_test"));
        Modules = Read.List(team.Field("modules"), Read.String);
        GatewayUrl = Read.String(team.Field("gateway_url"));
        ApiKey = Read.String(team.Field("api_key"));
        ApiSecret = Read.String(team.Field("api_secret"));
        CreatedAt = Read.NonEmptyString(team.Field("created_at"));
    }

    /// <summary>The team's ten-digit number: <c>Options.Team</c> for its own client.</summary>
    public string Slug { get; }

    public string Name { get; }

    /// <summary>The IANA timezone its days are counted in, e.g. <c>Europe/Istanbul</c>.</summary>
    public string Timezone { get; }

    /// <summary>Whether payments on the team are test ones.</summary>
    public bool IsTest { get; }

    /// <summary>The modules the team uses; see <see cref="Enums.Module"/>.</summary>
    public IReadOnlyList<string> Modules { get; }

    /// <summary>The address of the team's own gateway, e.g. <c>https://sandbox.odemehub.com/api/1000000001/gateway</c>.</summary>
    public string GatewayUrl { get; }

    /// <summary>The team's own API key.</summary>
    public string ApiKey { get; }

    /// <summary>The team's own secret.</summary>
    public string ApiSecret { get; }

    public string? CreatedAt { get; }

    public override string ToString()
    {
        return $"PartnerTeam {{ Slug = {Slug}, Name = {Name}, Timezone = {Timezone}, IsTest = {IsTest}, Modules = [{string.Join(", ", Modules)}], GatewayUrl = {GatewayUrl}, ApiKey = {ApiKey}, ApiSecret = *****, CreatedAt = {CreatedAt} }}";
    }
}

/// <summary>
/// A team a partner opened, or whose modules it switched.
/// </summary>
public sealed record PartnerTeamDetails
{
    internal PartnerTeamDetails(JsonElement body)
    {
        Result = new Result(body);
        Team = new PartnerTeam(body.Field("team"));
    }

    public Result Result { get; }

    public PartnerTeam Team { get; }
}

/// <summary>
/// A page of the partner's teams asked after, oldest first; an empty list when
/// nothing matched.
/// </summary>
public sealed record PartnerTeamList
{
    internal PartnerTeamList(JsonElement body)
    {
        Result = new Result(body);
        Pagination = Pagination.Of(body.Field("pagination"));
        Teams = Read.List(body.Field("teams"), entry => new PartnerTeam(entry));
    }

    public Result Result { get; }

    /// <summary>Where this page stands among every team that matched; the gateway always says it, null only for an answer that leaves it out.</summary>
    public Pagination? Pagination { get; }

    public IReadOnlyList<PartnerTeam> Teams { get; }
}

/// <summary>
/// A partner's team deleted for good.
/// </summary>
public sealed record DeletedTeam
{
    internal DeletedTeam(JsonElement body)
    {
        Result = new Result(body);
        Slug = Read.String(body.Field("team").Field("slug"));
    }

    public Result Result { get; }

    /// <summary>The number of the team that was deleted.</summary>
    public string Slug { get; }
}

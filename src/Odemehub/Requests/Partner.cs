using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace Odemehub.Requests;

/// <summary>
/// A team a partner opens with its own credentials, free, with the modules
/// asked for. The answer carries the team's own credentials, which everything
/// done inside the team is done with. Sent through <see cref="PartnerClient"/>.
/// </summary>
public sealed class CreateTeam : Message
{
    /// <summary>What the team is called. Left out, the gateway names it.</summary>
    public string? Name { get; init; }

    /// <summary>An IANA timezone, e.g. <c>Europe/Istanbul</c>. Left out, the gateway's default.</summary>
    public string? Timezone { get; init; }

    /// <summary>The modules to switch on; see <see cref="Enums.Module"/>.</summary>
    public IReadOnlyList<string>? Modules { get; init; }

    internal override string Path => "create-team";

    internal override JsonObject ToBody()
    {
        var team = Fields.Said(
            ("name", Name),
            ("timezone", Timezone),
            ("modules", Fields.List(Modules)));

        return Fields.Said(("team", team.Count > 0 ? team : null));
    }
}

/// <summary>
/// The partner's teams asked after: the ones named by their numbers, or every
/// team it opened when none is named, a page at a time. Sent through
/// <see cref="PartnerClient"/>.
/// </summary>
public sealed class RetrieveTeams : Message
{
    /// <summary>The teams' ten-digit numbers, at most 250. Left out, every team the partner opened.</summary>
    public IReadOnlyList<string>? Slugs { get; init; }

    /// <summary>The page, from 1. Left out, the first.</summary>
    public int? Page { get; init; }

    /// <summary>How many teams a page holds, at most 250. Left out, 50 when <see cref="Page"/> is given and 250 when neither is.</summary>
    public int? PerPage { get; init; }

    internal override string Path => "retrieve-teams";

    internal override JsonObject ToBody()
    {
        return Fields.Said(
            ("slugs", Fields.List(Slugs)),
            ("page", Page),
            ("per_page", PerPage));
    }
}

/// <summary>
/// The modules a partner's team is left with, named by its number in the
/// address and again in the body: exactly the ones sent are on, free, and the
/// rest are off. The ones only ödemehub switches stay as they are. Sent through
/// <see cref="PartnerClient"/>.
/// </summary>
public sealed class UpdateTeamModules : Message
{
    /// <summary>The team's ten-digit number.</summary>
    public required string Slug { get; init; }

    /// <summary>Every module to be on; an empty list switches them all off. See <see cref="Enums.Module"/>.</summary>
    public required IReadOnlyList<string> Modules { get; init; }

    internal override string Path => $"update-team-modules/{Slug}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(
            ("slug", Slug),
            ("modules", Fields.List(Modules)));
    }
}

/// <summary>
/// A partner's team to be deleted for good, with everything in it, named by
/// its number in the address and again in the body. Its credentials stop
/// working at once. Sent through <see cref="PartnerClient"/>.
/// </summary>
public sealed class DeleteTeam : Message
{
    /// <summary>The team's ten-digit number.</summary>
    public required string Slug { get; init; }

    internal override string Path => $"delete-team/{Slug}";

    internal override JsonObject ToBody()
    {
        return Fields.Of(("slug", Slug));
    }
}

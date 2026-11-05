using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Odemehub.Requests;
using Odemehub.Responses;

namespace Odemehub;

/// <summary>
/// The gateway, as a partner's application talks to it about the teams it
/// opens. Requests are signed with the partner's secret and the answers are
/// checked against it, exactly as a team's <see cref="Client"/> does with the
/// team's; the same exceptions are thrown for the same refusals.
/// </summary>
/// <remarks>
/// There is one method per endpoint under <c>/api/partner/</c>, named after it:
/// <c>create-team</c> is <c>CreateTeamAsync</c>, and takes a
/// <c>Requests.CreateTeam</c>. A team is named by its ten-digit number; one the
/// partner did not open is not found (404).
///
/// Everything done inside a team — its payment accounts, webhook addresses,
/// checkout design, payments — is done with the team's own credentials, which
/// every answer here carries; <see cref="TeamClient"/> builds that client.
///
/// A client holds no state beyond its options, so one can be shared across
/// the application for its whole life, e.g. registered as a singleton.
/// </remarks>
public sealed class PartnerClient
{
    private readonly PartnerOptions _options;
    private readonly Transport _transport;

    /// <param name="options">The address and the partner's credentials.</param>
    /// <param name="http">
    /// The HTTP client the requests go through, for an application that
    /// already configures one (IHttpClientFactory, a proxy). Left out, one
    /// shared client is used.
    /// </param>
    public PartnerClient(PartnerOptions options, HttpClient? http = null)
    {
        _options = options;
        _transport = new Transport(options.BaseUrl, options.Path, options.ApiKey, options.ApiSecret, options.Timeout, http);
    }

    /// <summary>
    /// Open a team, free, with the modules asked for. The answer carries the
    /// team's own credentials.
    /// </summary>
    public async Task<PartnerTeamDetails> CreateTeamAsync(CreateTeam? team = null, CancellationToken cancellationToken = default)
    {
        return new PartnerTeamDetails(await _transport.SendAsync(team ?? new CreateTeam(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// The partner's teams — by number, or every one it opened — a page at a
    /// time, oldest first.
    /// </summary>
    public async Task<PartnerTeamList> RetrieveTeamsAsync(RetrieveTeams? teams = null, CancellationToken cancellationToken = default)
    {
        return new PartnerTeamList(await _transport.SendAsync(teams ?? new RetrieveTeams(), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Leave a team with exactly the modules sent on, free.
    /// </summary>
    public async Task<PartnerTeamDetails> UpdateTeamModulesAsync(UpdateTeamModules team, CancellationToken cancellationToken = default)
    {
        return new PartnerTeamDetails(await _transport.SendAsync(team, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Delete a team for good, with everything in it. Its credentials stop
    /// working at once.
    /// </summary>
    public async Task<DeletedTeam> DeleteTeamAsync(DeleteTeam team, CancellationToken cancellationToken = default)
    {
        return new DeletedTeam(await _transport.SendAsync(team, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// A client for one of the partner's teams, with the team's own
    /// credentials: the same address, the same timeout and the same HTTP
    /// client as this one.
    /// </summary>
    public Client TeamClient(PartnerTeam team)
    {
        return new Client(new Options
        {
            BaseUrl = _options.BaseUrl,
            Team = team.Slug,
            ApiKey = team.ApiKey,
            ApiSecret = team.ApiSecret,
            Timeout = _options.Timeout,
        }, _transport.Http);
    }
}

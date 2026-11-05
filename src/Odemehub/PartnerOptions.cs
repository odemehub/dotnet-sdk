using System;

namespace Odemehub;

/// <summary>
/// The address the gateway is reached at and a partner's own credentials,
/// which only ever open the partner endpoints: the ones that open, ask after,
/// switch and delete the partner's teams. Everything done inside a team is
/// done with that team's own credentials, through a <see cref="Client"/>.
/// </summary>
public sealed class PartnerOptions
{
    /// <summary>The address the application is served from, e.g. https://sandbox.odemehub.com while building and https://app.odemehub.com once live.</summary>
    public required string BaseUrl { get; init; }

    public required string ApiKey { get; init; }

    public required string ApiSecret { get; init; }

    /// <summary>How long a request may take. Left out, a minute.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>
    /// The path of a partner endpoint, as it is signed: with its leading slash
    /// and nothing in front of it.
    /// </summary>
    public string Path(string endpoint)
    {
        return $"/api/partner/{endpoint}";
    }

    /// <summary>
    /// The full address of a partner endpoint.
    /// </summary>
    public string Url(string endpoint)
    {
        return BaseUrl.TrimEnd('/') + Path(endpoint);
    }

    public override string ToString()
    {
        return $"PartnerOptions {{ BaseUrl = {BaseUrl}, Timeout = {Timeout} }}";
    }
}

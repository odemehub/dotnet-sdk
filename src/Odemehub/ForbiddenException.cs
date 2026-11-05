namespace Odemehub;

/// <summary>
/// The credentials were fine but the team may not do this (HTTP 403): it has
/// an unpaid balance, the module the endpoint belongs to is turned off, or the
/// endpoint is open only to a team a partner opened. The message says which. ödemehub turns modules on; get in touch to have
/// one opened.
/// </summary>
public class ForbiddenException : OdemehubException
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

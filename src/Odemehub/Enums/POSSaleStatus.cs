namespace Odemehub.Enums;

/// <summary>
/// Where a POS sale stands. <see cref="Pending"/> is queued and
/// <see cref="Processing"/> is at the device; <see cref="Printed"/> is a
/// Shopify POS sale whose receipt is out but whose order is not yet marked
/// paid. <see cref="Completed"/> is done. <see cref="Unprinted"/> took the
/// money but printed no receipt: send the same reference again to print it.
/// <see cref="Failed"/> took nothing or stopped partway: send it again, or
/// cancel it.
/// </summary>
/// <remarks>
/// <see cref="Unknown"/> stands for a value this version of the client does
/// not know yet: the gateway may grow a new one, and an answer carrying it is
/// still read rather than turned down. It is never sent.
/// </remarks>
public enum POSSaleStatus
{
    Unknown = 0,
    Pending,
    Processing,
    Printed,
    Completed,
    Unprinted,
    Failed,
    Cancelled,
}

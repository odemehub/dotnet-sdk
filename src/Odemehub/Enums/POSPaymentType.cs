namespace Odemehub.Enums;

/// <summary>
/// How the customer pays for a POS sale: in cash, by card, or split into
/// parts. A part of a split sale is itself cash or card, never split.
/// </summary>
/// <remarks>
/// <see cref="Unknown"/> stands for a value this version of the client does
/// not know yet: the gateway may grow a new one, and an answer carrying it is
/// still read rather than turned down. It is never sent.
/// </remarks>
public enum POSPaymentType
{
    Unknown = 0,
    Cash,
    Card,
    Split,
}

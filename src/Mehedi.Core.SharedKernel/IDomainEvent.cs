namespace Mehedi.Core.SharedKernel
{
    /// <summary>
    /// Marker for a domain event. It has no dependency on any mediator or message bus: publish it with
    /// whatever in-process dispatcher you use (for example Mehedi.Mediator, whose notifications need no marker interface).
    /// </summary>
#pragma warning disable CA1040 // Avoid empty interfaces
    public interface IDomainEvent
#pragma warning restore CA1040 // Avoid empty interfaces
    {
    }
}

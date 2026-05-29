namespace Kama.Domain;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.Now;
    }

    protected DomainEvent(Guid id, DateTime occuredOn)
    {
        Id = id;
        OccurredOnUtc = occuredOn;
    }

    public Guid Id { get; init; }

    public DateTime OccurredOnUtc { get; init; }
}

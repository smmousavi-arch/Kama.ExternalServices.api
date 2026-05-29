namespace Kama.Domain;

public abstract class Entity
{
    private readonly List<IDomainEvent> _domainevents = [];

    protected Entity()
    {
    }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => [.. _domainevents];

    public void ClearDomainEvents()
    {
        _domainevents.Clear();
    }

    protected void Raise(IDomainEvent domainEvent)
    {
        _domainevents?.Add(domainEvent);
    }
}

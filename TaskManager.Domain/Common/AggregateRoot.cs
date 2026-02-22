namespace TaskManager.Domain.Common
{
    public abstract class AggregateRoot
    {
        // every aggregate root should have an Id, and it should be protected set so that only the aggregate itself can change it (usually in the constructor when creating a new instance)
        public Guid Id { get; protected set; }

    }
}
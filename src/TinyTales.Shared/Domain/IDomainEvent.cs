using MediatR;

namespace TinyTales.Shared.Domain;

public interface IDomainEvent : INotification
{
    Guid Id { get; }

    DateTimeOffset OccurredOnUtc { get; }
}

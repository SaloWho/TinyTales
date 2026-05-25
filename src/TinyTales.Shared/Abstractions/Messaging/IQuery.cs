using MediatR;

namespace TinyTales.Shared.Abstractions.Messaging;

public interface IQuery<out TResponse> : IRequest<TResponse>;

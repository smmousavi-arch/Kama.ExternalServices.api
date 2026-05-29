using Kama.Domain;
using MediatR;

namespace Kama.Application.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
public interface IQuery : IRequest<Result>;

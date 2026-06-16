using MediatR;

namespace StackOverflow.StackOverflow.Application.Cores.Abstractions;

public interface IQuery<TResponse> : IRequest<TResponse>{};
public interface IQuery : IRequest;

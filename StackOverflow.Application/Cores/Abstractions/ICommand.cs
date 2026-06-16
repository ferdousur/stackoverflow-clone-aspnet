using MediatR;

namespace StackOverflow.StackOverflow.Application.Cores.Abstractions;

public interface ICommand<TResponse> : IRequest<TResponse>{};
public interface ICommand : IRequest;

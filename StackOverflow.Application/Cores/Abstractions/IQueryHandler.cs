using MediatR;

namespace StackOverflow.StackOverflow.Application.Cores.Abstractions;

public interface IQueryHandler<TQuery , TResponse> : 
        IRequestHandler<TQuery,TResponse> where TQuery : IRequest<TResponse>; 

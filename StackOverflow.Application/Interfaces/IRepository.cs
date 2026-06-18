

using System.Linq.Expressions;
using StackOverflow.StackOverflow.Application.CommonForPagination;

namespace StackOverflow.StackOverflow.Application.Interfaces;

public interface IRepository<T>
{
    Task<T> CreateAsync(T entity);
    Task<PagedResult<T>> GetAllAsync(PaginationParams input);
    Task SaveChangesAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<T?> GetByIdAsync(Guid id);
    Task<T> UpdateAsync(Guid id, T entity);
    Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> AsQueryable();
}
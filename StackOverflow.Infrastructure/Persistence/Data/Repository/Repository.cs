using StackOverflow.StackOverflow.Infrastructure.Persistence.Data.DbContext;
using StackOverflow.StackOverflow.Application.CommonForPagination;
using Microsoft.EntityFrameworkCore;
using StackOverflow.StackOverflow.Application.Interfaces;
using StackOverflow.StackOverflow.Infrastructure.Extexsion;
using System.Linq.Expressions;

namespace StackOverflow.StackOverflow.Infrastructure.Persistence.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<T> CreateAsync(T entity)
    {
        await _context.AddAsync(entity);
        return entity;
    }
    public async Task<PagedResult<T>> GetAllAsync(PaginationParams input)
    {
        IQueryable<T> query = _dbSet.AsNoTracking();
        return await query.ToPagedResultAsync(input.PageNumber, input.PageSize);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null) return false;

        _context.Remove(entity);

        return true;
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<T> UpdateAsync(Guid id, T entity)
    {
        var existingEntity = await _dbSet.FindAsync(id);
        if (existingEntity == null)
            return null!;

        _context.Entry(existingEntity).CurrentValues.SetValues(entity);

        return existingEntity;
    }

    public async Task<T?> GetByConditionAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
    }

    public async Task<T?> FilterByQuestionTagAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
    }

    public IQueryable<T> AsQueryable()
    {
        return _dbSet.AsNoTracking();
    }
}


using Mapster;
using Microsoft.EntityFrameworkCore;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Pagination;
using Sofra.Infrastructure.Persistent;
using System.Linq.Expressions;

namespace Sofra.Infrastructure.Repositories;

public class Repository<T>(SofraDbContext context) : IRepository<T>
    where T : class
{
    protected SofraDbContext Context { get; } = context;

    public Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Set<T>().FindAsync([id], cancellationToken).AsTask();

    public Task<TDto?> ProjectToAsync<TDto>(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        context.Set<T>()
            .Where(predicate)
            .ProjectToType<TDto>(TypeAdapterConfig.GlobalSettings)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
   => context.Set<T>().FirstOrDefaultAsync(predicate, cancellationToken);

    public Task<T?> SingleOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
   => context.Set<T>().SingleOrDefaultAsync(predicate, cancellationToken);

    public Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
   => context.Set<T>().AnyAsync(predicate, cancellationToken);

    public async Task<IReadOnlyList<T>> ListAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
   =>
        predicate is null
            ? await context.Set<T>().ToListAsync(cancellationToken)
            : await context.Set<T>().Where(predicate).ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await context.Set<T>().AddAsync(entity, cancellationToken);

    public void Delete(T entity) => context.Set<T>().Remove(entity);

    public async Task<PagedResult<TDto>> ToPagedResultAsync<TDto>(
        IQueryable<TDto> query,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TDto>(items, pagination.PageNumber, pagination.PageSize, totalCount);
    }
}



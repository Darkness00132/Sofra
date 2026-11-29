using Sofra.Application.Common.Pagination;
using System.Linq.Expressions;

namespace Sofra.Application.Common.Interfaces;

public interface IRepository<T>
    where T : class
{
    Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TDto?> ProjectToAsync<TDto>(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<T?> SingleOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ListAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TDto>> ToPagedResultAsync<TDto>(
        IQueryable<TDto> query,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    void Delete(T entity);
}



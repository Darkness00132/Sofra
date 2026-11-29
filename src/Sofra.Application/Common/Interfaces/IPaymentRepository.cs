using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Admin.Dtos;
using Sofra.Application.Features.Admin.ListPayments;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<PagedResult<PaymentResponse>> ListAsync(
        PaymentListFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);
}



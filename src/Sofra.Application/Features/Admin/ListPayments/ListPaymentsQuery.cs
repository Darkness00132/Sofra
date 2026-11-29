using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Admin.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Admin.ListPayments;

public record ListPaymentsQuery(PaymentListFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<PaymentResponse>>>;



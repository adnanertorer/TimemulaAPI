using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.PaymentRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.PaymentServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.PaymentServices;

public class PaymentService(
    IPaymentRepository repo,
    ILogger<PaymentService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IPaymentService
{
    public Task<BaseResponse<Payment>> Add(PaymentModel resource, CancellationToken cancellationToken)
    {
        return Execute(async () =>
            {
                var entity = new Payment
                {
                    AccountingTransactionId = resource.AccountingTransactionId,
                    PaymentAmount = resource.PaymentAmount,
                    IsDeleted = false,
                    SupplierId = resource.SupplierId,
                    CashBoxId = resource.CashBoxId,
                    Description = resource.Description
                };
                return await repo.Add(entity, cancellationToken);
            });
    }

    public Task<BaseResponse<Payment>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<Payment>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<Payment>>> ListByFilter(PageRequestWithPaymentFilterRequest request, CancellationToken cancellationToken)
        => Execute(() =>
        {
            request.PaymentFilter.CompanyId = CompanyId;
            return repo.ListByFilter(request.PageRequest, request.PaymentFilter, cancellationToken);
        });

    public Task<BaseResponse<Payment>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Payment>> Update(PaymentModel resource, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.Description = resource.Description;
            entity.AccountingTransactionId = resource.AccountingTransactionId;
            entity.PaymentAmount = resource.PaymentAmount;
            entity.CashBoxId= resource.CashBoxId;
            entity.SupplierId = resource.SupplierId;
           
            return await repo.Update(entity, cancellationToken); });
}

using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.PaymentTypeRepositories;
using Timemula.Application.Services.Features.PaymentTypeServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.PaymentTypeServices;

public class PaymentTypeService(
    IPaymentTypeRepository repo,
    ILogger<PaymentTypeService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IPaymentTypeService
{
    public Task<BaseResponse<PaymentType>> Add(PaymentTypeModel resource, CancellationToken cancellationToken)
        => Execute(() => repo.Add(Map(resource), cancellationToken));

    public Task<BaseResponse<PaymentType>> Update(PaymentTypeModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.IsActive = resource.IsActive;
            entity.PaymentTypeName = resource.PaymentTypeName;
            return await repo.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<PaymentType>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<PaymentType>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, UserId, cancellationToken));

    public Task<BaseResponse<PaymentType>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    private static PaymentType Map(PaymentTypeModel resource) => new()
    {
        Id = resource.Id,
        IsActive = resource.IsActive,
        PaymentTypeName = resource.PaymentTypeName,
        CreatedAt = resource.CreatedAt,
        CreatedBy = resource.CreatedBy
    };
}

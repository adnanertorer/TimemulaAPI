using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.InstallmentSubRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.InstallmentSubServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.InstallmentSubServices;

public class InstallmentSubService(
    IInstallmentSubRepository repository,
    ILogger<InstallmentSubService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IInstallmentSubService
{
    public Task<BaseResponse<InstallmentResultResource>> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
        => Execute(async () => await repository.Add(resource, cancellationToken));

    public Task<BaseResponse<InstallmentSub>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<InstallmentSubDto>>> List(PageRequest request, CancellationToken cancellationToken)
        => Execute(() => repository.List(request, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<InstallmentSubDto>>> ListByMain(PageRequestWithInstallmentMainIdRequest request, CancellationToken cancellationToken)
        => Execute(() => repository.ListByMain(request.PageRequest, request.InstallmentId, cancellationToken));

    public Task<BaseResponse<InstallmentSub>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public Task<BaseResponse<InstallmentSub>> Update(InstallmentSubRequestModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repository.GetDetail(resource.Id, cancellationToken);
            entity.InstallmentMainId = resource.InstallmentMainId;
            entity.PaymentDate = resource.PaymentDate;
            entity.PaymentAmount = resource.PaymentAmount;
            entity.IsPayment = resource.IsPayment;
            entity.PaymentAt = resource.PaymentAt;
            return await repository.Update(entity, cancellationToken);
        });
}

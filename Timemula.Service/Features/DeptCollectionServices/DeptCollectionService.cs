using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.DeptCollectionRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.DeptCollectionServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.DeptCollectionServices;

public class DeptCollectionService(
    IDeptCollectionRepository repo,
    ILogger<DeptCollectionService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IDeptCollectionService
{
    public Task<BaseResponse<DeptCollection>> Add(DeptCollectionModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new DeptCollection
            {
                CollectionAmount = resource.CollectionAmount,
                CashBoxId = resource.CashBoxId,
                CustomerId = resource.CustomerId,
                Description = resource.Description,
                IsDeleted = false
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<DeptCollection>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<DeptCollectionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<Paginate<DeptCollectionModel>>> GetByFilter(PageRequestWithDeptCollectionFilterRequest request, CancellationToken cancellationToken)
        => Execute(() =>
        {
            request.Filter.CompanyId = CompanyId;
            return repo.GetByFilter(request.PageRequest, request.Filter, cancellationToken);
        });

    public Task<BaseResponse<DeptCollection>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<InstallmentDeptCollectionResource>> AddInstallmentDetail(InstallmentDeptCollectionResource resource, CancellationToken cancellationToken)
        => Execute(async () => await repo.AddInstallmentDetail(resource, cancellationToken));

    public Task<BaseResponse<DeptCollection>> Update(DeptCollectionModel resource, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.Description = resource.Description;
            entity.CollectionAmount = resource.CollectionAmount;
            entity.CashBoxId = resource.CashBoxId;
            entity.CustomerId = resource.CustomerId;

            return await repo.Update(entity, cancellationToken);
        });
}

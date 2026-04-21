using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ParentTypeRepositories;
using Timemula.Application.Services.Features.ParentTypeServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ParentTypeServices;

public class ParentTypeService(
    IParentTypeRepository repo,
    ILogger<ParentTypeService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IParentTypeService
{
    public Task<BaseResponse<ParentType>> Add(ParentTypeModel parentType, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new ParentType
            {
                ParentTypeName = parentType.ParentTypeName,
                IsActive = parentType.IsActive
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<ParentType>> Update(ParentTypeModel parentType, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(parentType.Id, cancellationToken);
            entity.IsActive = parentType.IsActive;
            entity.ParentTypeName = parentType.ParentTypeName;
            return await repo.Update(entity, cancellationToken); });

    public Task<BaseResponse<ParentType>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<ParentType>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<ParentType>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));
}

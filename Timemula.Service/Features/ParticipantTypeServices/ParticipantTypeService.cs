using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ParticipantTypeRepositories;
using Timemula.Application.Services.Features.ParticipantTypeServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ParticipantTypeServices;

public class ParticipantTypeService(
    IParticipantType repo,
    ILogger<ParticipantTypeService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IParticipantTypeService
{
    public Task<BaseResponse<ParticipantType>> Add(ParticipantTypeModel resource, CancellationToken cancellationToken)
        => Execute(() => repo.Add(Map(resource), cancellationToken));

    public Task<BaseResponse<ParticipantType>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetById(id, cancellationToken));

    public Task<BaseResponse<Paginate<ParticipantType>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, cancellationToken));

    public Task<BaseResponse<ParticipantType>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<ParticipantType>> Update(ParticipantTypeModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetById(resource.Id, cancellationToken);
            entity.ParticipantTypeName = resource.ParticipantTypeName;
            return await repo.Update(entity, cancellationToken);
        });

    private static ParticipantType Map(ParticipantTypeModel resource) => new()
    {
        Id = resource.Id,
        ParticipantTypeName = resource.ParticipantTypeName,
        CreatedAt = resource.CreatedAt,
        CreatedBy = resource.CreatedBy
    };
}

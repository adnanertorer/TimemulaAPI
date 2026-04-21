using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ParticipantRepositories;
using Timemula.Application.Services.Features.ParticipantServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ParticipantServices;

public class ParticipantService(
    IParticipantRepository repo,
    ILogger<ParticipantService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IParticipantService
{
    public Task<BaseResponse<Participant>> Add(ParticipantModel resource, CancellationToken cancellationToken)
        => Execute(() => {
            var entity = new Participant
            {
                ParticipantName = resource.ParticipantName,
                IsActive = resource.IsActive
            };
            return repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<Participant>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetById(id, cancellationToken));

    public Task<BaseResponse<Paginate<Participant>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, cancellationToken));

    public Task<BaseResponse<Participant>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Participant>> Update(ParticipantModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetById(resource.Id, cancellationToken);
            entity.IsActive = resource.IsActive;
            entity.ParticipantName = resource.ParticipantName;
            return await repo.Update(entity, cancellationToken);
        });
}

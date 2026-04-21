using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ParticipantServices;

public interface IParticipantService
{
    Task<BaseResponse<Participant>> Add(ParticipantModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Participant>> Update(ParticipantModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<Participant>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Participant>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Participant>> GetDetail(long id, CancellationToken cancellationToken);
}

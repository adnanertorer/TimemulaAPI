using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ParticipantTypeServices;

public interface IParticipantTypeService
{
    Task<BaseResponse<ParticipantType>> Add(ParticipantTypeModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<ParticipantType>> Update(ParticipantTypeModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<ParticipantType>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<ParticipantType>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<ParticipantType>> GetDetail(long id, CancellationToken cancellationToken);
}

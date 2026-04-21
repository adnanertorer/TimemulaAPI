using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SubServiceClassroomServices;

public interface ISubServiceClassroomService
{
    Task<BaseResponse<SubServiceClassroom>> Add(SubServiceClassroomModel subServiceClassroom, CancellationToken cancellationToken);
    Task<BaseResponse<SubServiceClassroom>> Update(SubServiceClassroomModel subServiceClassroom, CancellationToken cancellationToken);
    Task<BaseResponse<SubServiceClassroom>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<SubServiceClassroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<SubServiceClassroom>> GetDetail(long id, CancellationToken cancellationToken);
}

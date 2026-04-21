using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ClassroomServices;

public interface IClassroomService
{
    Task<BaseResponse<Classroom>> Add(ClassroomModel classroom, CancellationToken cancellationToken);
    Task<BaseResponse<Classroom>> Update(ClassroomModel classroom, CancellationToken cancellationToken);
    Task<BaseResponse<Classroom>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Classroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Classroom>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(string name, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}
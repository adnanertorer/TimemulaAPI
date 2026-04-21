using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.PackageClassroomServices;

public interface IPackageClassroomService
{
    Task<BaseResponse<PackageClassroom>> Add(PackageClassroomModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<PackageClassroom>> AddSetup(ClassroomForLessonModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<PackageClassroom>> Update(PackageClassroomModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<PackageClassroom>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<PackageClassroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<PackageClassroom>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long lessonId, long classroomId, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> IsExists(long id, CancellationToken cancellationToken);
}

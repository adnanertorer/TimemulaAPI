using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.PackageClassroomRepositories;

public interface IPackageClassroomRepository
{
    Task<PackageClassroom> Add(PackageClassroom resource, CancellationToken cancellationToken);
    Task<PackageClassroom> AddSetup(ClassroomForLessonModel resource, CancellationToken cancellationToken);
    Task<PackageClassroom> Update(PackageClassroom resource, CancellationToken cancellationToken);
    Task<PackageClassroom> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<PackageClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<PackageClassroom> GetDetail(long id, CancellationToken cancellationToken);
    Task<StatusResource> IsExists(long lessonId, long classroomId, long companyId, CancellationToken cancellationToken);
    Task<StatusResource> IsExists(long id, CancellationToken cancellationToken);
}

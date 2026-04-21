using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;
namespace Timemula.Application.Repositories.EducatorClassroomRepositories;

public interface IEducatorClassroomRepository
{
    Task<EducatorClassroom> Add(EducatorClassroom resource, CancellationToken cancellationToken);
    Task<EducatorClassroom> Update(EducatorClassroom resource, CancellationToken cancellationToken);
    Task<EducatorClassroom> Remove(int id, CancellationToken cancellationToken);
    Task<Paginate<EducatorClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<EducatorClassroom> GetDetail(int id, CancellationToken cancellationToken);
}

using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.SubServiceClassroomRepositories;

public interface ISubServiceClassroomRepository
{
    Task<SubServiceClassroom> Add(SubServiceClassroom subServiceClassroom, CancellationToken cancellationToken);
    Task<SubServiceClassroom> Update(SubServiceClassroom subServiceClassroom, CancellationToken cancellationToken);
    Task<SubServiceClassroom> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<SubServiceClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<SubServiceClassroom> GetDetail(long id, CancellationToken cancellationToken);
}
using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.ClassroomRepositories
{
    public interface IClassroomRepository
    {
        Task<Classroom> Add(Classroom classroom, CancellationToken cancellationToken);
        Task<Classroom> Update(Classroom classroom, CancellationToken cancellationToken);
        Task<Classroom> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<Classroom>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<Classroom> GetDetail(long id, CancellationToken cancellationToken);
        Task<StatusResource> IsExist(string name, long companyId, CancellationToken cancellationToken);
        Task<StatusResource> IsExist(long id, CancellationToken cancellationToken);
    }
}
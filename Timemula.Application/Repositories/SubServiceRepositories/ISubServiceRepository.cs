using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.SubServiceRepositories;

public interface ISubServiceRepository
{
    Task<SubService> Add(SubService subService, CancellationToken cancellationToken);
    Task<SubService> Update(SubService subService, CancellationToken cancellationToken);
    Task<SubService> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<SubService>> List(PageRequest pageRequest, long id, long companyId, CancellationToken cancellationToken);
    Task<SubService> GetDetail(long id, CancellationToken cancellationToken);
}
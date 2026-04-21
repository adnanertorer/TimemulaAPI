using Timemula.Domain.Entities;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.ArtServiceRepositories
{
    public interface IArtServiceRepository
    {
        Task<MainService> Add(MainService artService, CancellationToken cancellationToken);
        Task<MainService> Update(MainService artService, CancellationToken cancellationToken);
        Task<MainService> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<MainService>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
        Task<MainService> GetDetail(long id, CancellationToken cancellationToken);
    }
}
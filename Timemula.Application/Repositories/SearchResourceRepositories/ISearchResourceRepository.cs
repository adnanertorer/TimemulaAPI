using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.SearchResourceRepositories;

public interface ISearchResourceRepository
{
    Task<SearchResource> Add(SearchResource searchResource, CancellationToken cancellationToken);
    Task<SearchResource> Update(SearchResource searchResource, CancellationToken cancellationToken);
    Task<SearchResource> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<SearchResource>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<SearchResource> GetDetail(long id, CancellationToken cancellationToken);
}
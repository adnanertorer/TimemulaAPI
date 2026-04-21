using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SearchResourceRepositories;
using Timemula.Application.Services.Features.SearchResourceServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SearchResourceServices;

public class SearchResourceService(
    ISearchResourceRepository repo,
    ILogger<SearchResourceService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISearchResourceService
{
    public Task<BaseResponse<SearchResource>> Add(SearchResourceModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new SearchResource
            {
                SearchResourceName = resource.SearchResourceName
            };
            return await repo.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<SearchResource>> Update(SearchResourceModel resource, CancellationToken cancellationToken)
    {
        return Execute(async () =>
        {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.SearchResourceName = resource.SearchResourceName;
            return await repo.Update(entity, cancellationToken);
        });
    }

    public Task<BaseResponse<SearchResource>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<SearchResource>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<SearchResource>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));
}

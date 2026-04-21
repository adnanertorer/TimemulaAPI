using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SearchResourceServices;

public interface ISearchResourceService
{
    Task<BaseResponse<SearchResource>> Add(SearchResourceModel searchResource, CancellationToken cancellationToken);
    Task<BaseResponse<SearchResource>> Update(SearchResourceModel searchResource, CancellationToken cancellationToken);
    Task<BaseResponse<SearchResource>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<SearchResource>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<SearchResource>> GetDetail(long id, CancellationToken cancellationToken);
}
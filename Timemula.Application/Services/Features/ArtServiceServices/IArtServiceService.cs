using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.ArtServiceServices;

public interface IArtServiceService
{
    Task<BaseResponse<MainService>> Add(MainServiceModel artService, CancellationToken cancellationToken);
    Task<BaseResponse<MainService>> Update(MainServiceModel artService, CancellationToken cancellationToken);
    Task<BaseResponse<MainService>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<MainService>>> List(ArtServiceListRequest artServiceListRequest, CancellationToken cancellationToken);
    Task<BaseResponse<MainService>> GetDetail(long id, CancellationToken cancellationToken);
}

using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.SubServiceServices;

public interface ISubServiceService
{
    Task<BaseResponse<SubService>> Add(SubServiceModel subService, CancellationToken cancellationToken);
    Task<BaseResponse<SubService>> Update(SubServiceModel subService, CancellationToken cancellationToken);
    Task<BaseResponse<SubService>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<SubService>>> List(PageRequestWithIdRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<SubService>> GetDetail(long id, CancellationToken cancellationToken);
}

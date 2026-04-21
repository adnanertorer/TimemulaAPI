using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.InstallmentMainServices;

public interface IInstallmentMainService
{
    Task<BaseResponse<InstallmentMain>> Add(InstallmentResultResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentMain>> Update(InstallmentResultResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentMain>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<InstallmentMainDto>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<InstallmentMainDto>>> ListByCustomer(PageRequestWithCustomerId request, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentMain>> GetDetail(long id, CancellationToken cancellationToken);
}

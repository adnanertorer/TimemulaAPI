using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.InstallmentSubServices;

public interface IInstallmentSubService
{
    Task<BaseResponse<InstallmentResultResource>> Add(InstallmentResultResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentSub>> Update(InstallmentSubRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentSub>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<InstallmentSubDto>>> List(PageRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<InstallmentSubDto>>> ListByMain(PageRequestWithInstallmentMainIdRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<InstallmentSub>> GetDetail(long id, CancellationToken cancellationToken);
}

using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Application.Services.Features.CustomerInstallmentServices;

public interface ICustomerInstallmentService
{
    Task<BaseResponse<InstallmentResultResource>> Add(CustomerInstallmentResource resource);
    Task<BaseResponse<InstallmentResultResource>> AddManuel(CustomerInstallmentRequestModel resource);
    Task<BaseResponse<CustomerInstallment>> Update(CustomerInstallmentRequestModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerInstallment>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerInstallmentModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CustomerInstallmentModel>>> ListByCustomer(PageRequestWithCustomerId pageRequestWithCustomer, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerInstallment>> GetDetail(long id, CancellationToken cancellationToken);
}

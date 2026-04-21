using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CustomerHealthServices;

public interface ICustomerHealthService
{
    Task<BaseResponse<CustomerHealth>> Add(CustomerHealthModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerHealth>> Update(CustomerHealthModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerHealth>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CustomerHealth>>> List(long customerId, CancellationToken cancellationToken);
    Task<BaseResponse<CustomerHealth>> GetDetail(long id, CancellationToken cancellationToken);
}

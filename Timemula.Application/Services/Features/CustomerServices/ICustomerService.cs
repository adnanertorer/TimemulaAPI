using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CustomerServices;

public interface ICustomerService
{
    Task<BaseResponse<Customer>> Add(CustomerModel classroom, CancellationToken cancellationToken);
    Task<BaseResponse<Customer>> Update(CustomerModel classroom, CancellationToken cancellationToken);
    Task<BaseResponse<Customer>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Customer>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<Customer>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<Gender>>> GetGenders(CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<Customer>>> GetByFilter(PageRequestWithCustomerFilter pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<Customer>>> BirthDayInWeek(CancellationToken cancellationToken);
    Task<BaseResponse<List<Customer>>> AddFakeData(List<Customer> customers, CancellationToken cancellationToken);
}

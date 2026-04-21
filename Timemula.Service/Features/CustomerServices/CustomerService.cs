using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CustomerRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CustomerServices;

public class CustomerService(
    ICustomerRepository repo,
    ILogger<CustomerService> logger,
    ICurrentUser currentUser) : BaseService(logger, currentUser), ICustomerService
{
    public Task<BaseResponse<List<Customer>>> AddFakeData(List<Customer> customers, CancellationToken cancellationToken)
        => Execute(() => repo.AddFakeDatas(customers, cancellationToken));

    public Task<BaseResponse<Customer>> Add(CustomerModel customer, CancellationToken cancellationToken)
        => Execute(async () => await repo.Add(customer, cancellationToken));

    public Task<BaseResponse<Customer>> Update(CustomerModel customer, CancellationToken cancellationToken)
        => Execute(() => repo.Update(customer, cancellationToken));

    public Task<BaseResponse<Customer>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<Customer>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(pageRequest, CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<Gender>>> GetGenders(CancellationToken cancellationToken)
        => Execute(() => repo.GetGenders(cancellationToken));

    public Task<BaseResponse<Customer>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<Customer>>> GetByFilter(PageRequestWithCustomerFilter pageRequest, CancellationToken cancellationToken)
        => Execute(() =>
        {
            pageRequest.Filter.CompanyId = CompanyId;
            return repo.GetByFilter(pageRequest.PageRequest, pageRequest.Filter, cancellationToken);
        });

    public Task<BaseResponse<IEnumerable<Customer>>> BirthDayInWeek(CancellationToken cancellationToken)
        => Execute(() => repo.BirthDayInWeek(CompanyId, cancellationToken));
}

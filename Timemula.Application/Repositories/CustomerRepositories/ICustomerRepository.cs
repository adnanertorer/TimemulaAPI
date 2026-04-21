using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.CustomerRepositories;

public interface ICustomerRepository
{
    Task<Customer> Add(CustomerModel customer, CancellationToken cancellationToken);
    Task<Customer> Update(CustomerModel customer, CancellationToken cancellationToken);
    Task<Customer> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<Customer>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
    Task<Customer> GetDetail(long id, CancellationToken cancellationToken);
    Task<IEnumerable<Gender>> GetGenders(CancellationToken cancellationToken);
    Task<Paginate<Customer>> GetByFilter(PageRequest pageRequest, FilterCustomer resource, CancellationToken cancellationToken);
    Task<IEnumerable<Customer>> BirthDayInWeek(long companyId, CancellationToken cancellationToken);
    Task<List<Customer>> AddFakeDatas(List<Customer> data, CancellationToken cancellationToken);
}

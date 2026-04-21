using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.CustomerHealthRepositories;

public interface ICustomerHealthRepository
{
    Task<CustomerHealth> Add(CustomerHealth resource, CancellationToken cancellationToken);
    Task<CustomerHealth> Update(CustomerHealth resource, CancellationToken cancellationToken);
    Task<CustomerHealth> Remove(long id, CancellationToken cancellationToken);
    Task<IEnumerable<CustomerHealth>> List(long customerId, CancellationToken cancellationToken);
    Task<CustomerHealth> GetDetail(long id, CancellationToken cancellationToken);
}

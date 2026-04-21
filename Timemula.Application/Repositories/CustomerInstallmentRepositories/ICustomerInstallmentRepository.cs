using Timemula.WebApi.Domain.Resources;
using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;


namespace Timemula.Application.Repositories.CustomerInstallmentRepositories;

public interface ICustomerInstallmentRepository
{
    InstallmentResultResource Add(CustomerInstallmentResource resource);
    InstallmentResultResource AddManuel(CustomerInstallment resource);
    Task<CustomerInstallment> Update(CustomerInstallment resource, CancellationToken cancellationToken);
    Task<CustomerInstallment> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<CustomerInstallmentModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<Paginate<CustomerInstallmentModel>> ListByCustomer(long customerId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<CustomerInstallment> GetDetail(long id, CancellationToken cancellationToken);
}

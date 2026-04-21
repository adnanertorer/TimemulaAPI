using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.InstallmentMainRepositories
{
    public interface IInstallmentMainRepository
    {
        Task<InstallmentMain> Add(InstallmentResultResource resource, CancellationToken cancellationToken);
        Task<InstallmentMain> Update(InstallmentResultResource resource, CancellationToken cancellationToken);
        Task<InstallmentMain> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<InstallmentMainDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<Paginate<InstallmentMainDto>> ListByCustomer(PageRequest pageRequest, long customerId, CancellationToken cancellationToken);
        Task<InstallmentMain> GetDetail(long id, CancellationToken cancellationToken);
    }
}

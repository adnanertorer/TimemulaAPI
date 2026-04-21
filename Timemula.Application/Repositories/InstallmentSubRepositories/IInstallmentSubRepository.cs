using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.InstallmentSubRepositories
{
    public interface IInstallmentSubRepository
    {
        Task<InstallmentResultResource> Add(InstallmentResultResource resource, CancellationToken cancellationToken);
        Task<InstallmentSub> Update(InstallmentSub resource, CancellationToken cancellationToken);
        Task<InstallmentSub> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<InstallmentSubDto>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<Paginate<InstallmentSubDto>> ListByMain(PageRequest pageRequest, long installmentMainId, CancellationToken cancellationToken);
        Task<InstallmentSub> GetDetail(long id, CancellationToken cancellationToken);
    }
}

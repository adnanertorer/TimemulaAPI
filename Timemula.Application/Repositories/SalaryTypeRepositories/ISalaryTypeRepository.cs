using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.SalaryTypeRepositories
{
    public interface ISalaryTypeRepository
    {
        Task<SalaryType> Add(SalaryType salaryType, CancellationToken cancellationToken);
        Task<SalaryType> Update(SalaryType salaryType, CancellationToken cancellationToken);
        Task<SalaryType> Remove(long id, CancellationToken cancellationToken);
        Task<Paginate<SalaryType>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken);
        Task<SalaryType> GetDetail(long id, CancellationToken cancellationToken);
    }
}
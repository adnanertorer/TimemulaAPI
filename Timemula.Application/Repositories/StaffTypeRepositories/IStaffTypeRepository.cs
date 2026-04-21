using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.StaffTypeRepositories;

public interface IStaffTypeRepository
{
    Task<StaffType> Add(StaffType staffType, CancellationToken cancellationToken);
    Task<StaffType> Update(StaffType staffType, CancellationToken cancellationToken);
    Task<StaffType> Remove(long id, CancellationToken cancellationToken);
    Task<IEnumerable<StaffType>> List(long companyId, CancellationToken cancellationToken);
    Task<StaffType> GetDetail(long id, CancellationToken cancellationToken);
}
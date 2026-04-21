using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.BloodGroupRepositories
{
    public interface IBloodGroupRepository
    {
        Task<BloodGroup> Add(BloodGroup bloodGroup, CancellationToken cancellationToken);
        Task<BloodGroup> Update(BloodGroup bloodGroup, CancellationToken cancellationToken);
        Task<BloodGroup> Remove(long id, CancellationToken cancellationToken);
        Task<IEnumerable<BloodGroup>> List(CancellationToken cancellationToken);
        Task<BloodGroup> GetDetail(long id, CancellationToken cancellationToken);
    }
}
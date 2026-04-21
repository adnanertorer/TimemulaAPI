using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.CashBoxRepositories
{
    public interface ICashBoxRepository
    {
        Task<CashBox> Add(CashBoxModel resource, CancellationToken cancellationToken);
        Task<CashBox> Update(CashBox resource, CancellationToken cancellationToken);
        Task<CashBox> Remove(long id, CancellationToken cancellationToken);
        Task<IEnumerable<CashBox>> List(long companyId, CancellationToken cancellationToken);
        Task<CashBox> GetDetail(long id, CancellationToken cancellationToken);
    }
}

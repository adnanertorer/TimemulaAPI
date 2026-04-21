using Timemula.Domain.Entities;
using Timemula.Application.Dtos;
using Adoroid.Core.Repository.Paging;
using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Repositories.CashBoxTransactionRepositories;

public interface ICashBoxTransactionRepository
{
    Task<CashBoxTransaction> Add(CashBoxTransaction resource, CancellationToken cancellationToken);
    Task<CashBoxTransaction> Update(CashBoxTransaction resource, CancellationToken cancellationToken);
    Task<CashBoxTransaction> Remove(long id, CancellationToken cancellationToken);
    Task<Paginate<CashBoxTransactionModel>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<CashBoxTransaction> GetDetail(long id, CancellationToken cancellationToken); 
    Task<Paginate<CashBoxTransactionModel>> ListByFilter(CashBoxFilter filter, PageRequest pageRequest, CancellationToken cancellationToken);
    Task<IEnumerable<CashBoxTransactionType>> TransactionTypes(CancellationToken cancellationToken);
    Task<IEnumerable<CashBoxReportResource>> CashBoxGeneralReport(long companyId, CancellationToken cancellationToken);
}

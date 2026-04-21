using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CashBoxTransactionServices;

public interface ICashBoxTransactionService
{
    Task<BaseResponse<CashBoxTransaction>> Add(CashBoxTransaction resource, CancellationToken cancellationToken);
    Task<BaseResponse<CashBoxTransaction>> Update(CashBoxTransaction resource, CancellationToken cancellationToken);
    Task<BaseResponse<CashBoxTransaction>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CashBoxTransactionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken);
    Task<BaseResponse<CashBoxTransaction>> GetDetail(long id, CancellationToken cancellationToken);
    Task<BaseResponse<Paginate<CashBoxTransactionModel>>> ListByFilter(CashBoxFilterWithPageRequest request, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CashBoxTransactionType>>> TransactionTypes(CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CashBoxReportResource>>> CashBoxReportGeneral(CancellationToken cancellationToken);
}

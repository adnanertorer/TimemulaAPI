using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CashBoxTransactionRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CashBoxTransactionServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CashBoxTransactionServices;

public class CashBoxTransactionService(
    ICashBoxTransactionRepository repo,
    ICurrentUser currentUser,
    ILogger<CashBoxTransactionService> logger)
        : BaseService(logger, currentUser), ICashBoxTransactionService
{
    public Task<BaseResponse<CashBoxTransaction>> Add(CashBoxTransaction resource, CancellationToken cancellationToken)
    {
        return Execute(() => repo.Add(resource, cancellationToken));
    }

    public Task<BaseResponse<IEnumerable<CashBoxReportResource>>> CashBoxReportGeneral(CancellationToken cancellationToken)
        => Execute(() => repo.CashBoxGeneralReport(CompanyId, cancellationToken));

    public Task<BaseResponse<CashBoxTransaction>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<Paginate<CashBoxTransactionModel>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(UserId, pageRequest, cancellationToken));

    public Task<BaseResponse<Paginate<CashBoxTransactionModel>>> ListByFilter(CashBoxFilterWithPageRequest request, CancellationToken cancellationToken)
    {
        request.CompanyId = CompanyId;
        request.CashBoxFilter.CompanyId = CompanyId;
        return Execute(() => repo.ListByFilter(request.CashBoxFilter, request.PageRequest, cancellationToken));
    }

    public Task<BaseResponse<CashBoxTransaction>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<CashBoxTransactionType>>> TransactionTypes(CancellationToken cancellationToken)
        => Execute(() => repo.TransactionTypes(cancellationToken));

    public Task<BaseResponse<CashBoxTransaction>> Update(CashBoxTransaction resource, CancellationToken cancellationToken)
        => Execute(() => repo.Update(resource, cancellationToken));
}

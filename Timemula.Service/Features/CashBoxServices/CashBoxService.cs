using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.CashBoxRepositories;
using Timemula.Application.Services.Features.CashBoxServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.CashBoxServices;

public class CashBoxService(
    ICashBoxRepository repo,
    ICurrentUser currentUser,
    ILogger<CashBoxService> logger)
        : BaseService(logger, currentUser), ICashBoxService
{
    public Task<BaseResponse<CashBox>> Add(CashBoxModel resource, CancellationToken cancellationToken)
        => Execute(() => repo.Add(resource, cancellationToken));

    public Task<BaseResponse<CashBox>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<CashBox>>> List(CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, cancellationToken));

    public Task<BaseResponse<CashBox>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<CashBox>> Update(CashBoxModel resource, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(resource.Id, cancellationToken);
            entity.Iban = resource.Iban;
            entity.BankAccountNumber = resource.BankAccountNumber;
            entity.CashBoxName = resource.CashBoxName;
            entity.CashBoxType = resource.CashBoxType;
            
            return await repo.Update(entity, cancellationToken); });
}

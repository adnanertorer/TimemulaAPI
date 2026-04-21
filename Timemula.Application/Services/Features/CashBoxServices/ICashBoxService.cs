using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.CashBoxServices;

public interface ICashBoxService
{
    Task<BaseResponse<CashBox>> Add(CashBoxModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CashBox>> Update(CashBoxModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<CashBox>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<CashBox>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<CashBox>> GetDetail(long id, CancellationToken cancellationToken);
}

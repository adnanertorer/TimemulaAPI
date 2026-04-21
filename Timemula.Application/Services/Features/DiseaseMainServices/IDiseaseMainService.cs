using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.DiseaseMainServices;

public interface IDiseaseMainService
{
    Task<BaseResponse<DiseaseMain>> Add(DiseaseMainModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseMain>> Update(DiseaseMainModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseMain>> Remove(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<DiseaseMain>>> List(CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseMain>> GetDetail(long id, CancellationToken cancellationToken);

    Task<BaseResponse<DiseaseSub>> AddSub(DiseaseSubModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseSub>> UpdateSub(DiseaseSubModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseSub>> RemoveSub(long id, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<DiseaseSub>>> ListSub(long mainId, CancellationToken cancellationToken);
    Task<BaseResponse<DiseaseSub>> GetDetailSub(long id, CancellationToken cancellationToken);
}

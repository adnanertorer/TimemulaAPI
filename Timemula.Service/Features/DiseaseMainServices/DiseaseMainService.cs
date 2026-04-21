using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.DiseaseMainRepositories;
using Timemula.Application.Services.Features.DiseaseMainServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.DiseaseMainServices;

public class DiseaseMainService(
    IDiseaseMainRepository diseaseMainRepository,
    ILogger<DiseaseMainService> logger,
    ICurrentUser currentUser)
    : BaseService(logger, currentUser), IDiseaseMainService
{
    public Task<BaseResponse<DiseaseMain>> Add(DiseaseMainModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new DiseaseMain
            {
                DiseaseCategoryName = resource.DiseaseCategoryName,
                IsActive = resource.IsActive
            };
            return await diseaseMainRepository.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<DiseaseSub>> AddSub(DiseaseSubModel resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = new DiseaseSub
            {
                IsRequiredDescription = resource.IsRequiredDescription,
                DiseaseMainId = resource.DiaseMainId,
                Description = resource.Description ?? "",
                DiseaseName = resource.DiaseName
            };
            return await diseaseMainRepository.AddSub(entity, cancellationToken);
        });

    public Task<BaseResponse<DiseaseMain>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.GetDetail(id, cancellationToken));

    public Task<BaseResponse<DiseaseSub>> GetDetailSub(long id, CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.GetDetailSub(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<DiseaseMain>>> List(CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.List(CompanyId, cancellationToken));

    public Task<BaseResponse<IEnumerable<DiseaseSub>>> ListSub(long mainId, CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.SubList(mainId, cancellationToken));

    public Task<BaseResponse<DiseaseMain>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<DiseaseSub>> RemoveSub(long id, CancellationToken cancellationToken)
        => Execute(() => diseaseMainRepository.RemoveSub(id, cancellationToken));

    public Task<BaseResponse<DiseaseMain>> Update(DiseaseMainModel resource, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await diseaseMainRepository.GetDetail(resource.Id, cancellationToken);
            entity.IsActive = resource.IsActive;
            entity.DiseaseCategoryName = resource.DiseaseCategoryName;
            return await diseaseMainRepository.Update(entity, cancellationToken); });

    public Task<BaseResponse<DiseaseSub>> UpdateSub(DiseaseSubModel resource, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await diseaseMainRepository.GetDetailSub(resource.Id, cancellationToken);
            entity.IsActive = resource.IsActive;
            entity.IsRequiredDescription = resource.IsRequiredDescription;
            entity.DiseaseMainId = resource.DiaseMainId;
            entity.Description = resource.Description ?? "";
            entity.DiseaseName = resource.DiaseName;
            
            return await diseaseMainRepository.UpdateSub(entity, cancellationToken); });
}

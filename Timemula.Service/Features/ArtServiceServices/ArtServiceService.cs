using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ArtServiceRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ArtServiceServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ArtServiceServices;

public class ArtServiceService(
    IArtServiceRepository artServiceRepository,
    ICurrentUser currentUser,
    ILogger<ArtServiceService> logger)
        : BaseService(logger, currentUser), IArtServiceService
{
    public Task<BaseResponse<MainService>> Add(MainServiceModel artService, CancellationToken cancellationToken)
        => Execute(() => { 
            var entity = new MainService
            {
                ServiceName = artService.ServiceName,
                IsActive = artService.IsActive
            };
           return artServiceRepository.Add(entity, cancellationToken);
        });

    public Task<BaseResponse<MainService>> Update(MainServiceModel artService, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = await artServiceRepository.GetDetail(artService.Id, cancellationToken);
            entity.IsActive = artService.IsActive;
            entity.ServiceName = artService.ServiceName;
            return await artServiceRepository.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<MainService>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => artServiceRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<MainService>>> List(ArtServiceListRequest artServiceListRequest, CancellationToken cancellationToken)
        => Execute(() => artServiceRepository.List(UserId, artServiceListRequest.PageRequest, cancellationToken));

    public Task<BaseResponse<MainService>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => artServiceRepository.GetDetail(id, cancellationToken));
}

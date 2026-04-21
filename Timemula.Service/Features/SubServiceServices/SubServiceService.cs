using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.SubServiceRepositories;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.SubServiceServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.SubServiceServices;

public class SubServiceService(
    ISubServiceRepository repository,
    ILogger<SubServiceService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), ISubServiceService
{
    public Task<BaseResponse<SubService>> Add(SubServiceModel s, CancellationToken cancellationToken)
        => Execute(async () => { 
            var entity = new SubService
            {
                IsActive = s.IsActive,
                MainServiceId = s.MainServiceId
            };
            return await repository.Add(entity, cancellationToken); });

    public Task<BaseResponse<SubService>> Update(SubServiceModel s, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repository.GetDetail(s.Id, cancellationToken);
            entity.IsActive = s.IsActive;
            entity.MainServiceId = s.MainServiceId;
            return await repository.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<SubService>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repository.Remove(id, cancellationToken));

    public async Task<BaseResponse<Paginate<SubService>>> List(PageRequestWithIdRequest request, CancellationToken cancellationToken)
        => await Execute(() => repository.List(request.PageRequest, request.Id, CompanyId, cancellationToken));

    public Task<BaseResponse<SubService>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repository.GetDetail(id, cancellationToken));
}

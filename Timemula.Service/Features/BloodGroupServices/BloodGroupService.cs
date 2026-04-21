using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.BloodGroupRepositories;
using Timemula.Application.Services.Features.BloodGroupServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.BloodGroupServices;

public class BloodGroupService(
    IBloodGroupRepository bloodGroupRepository,
    ICurrentUser currentUser,
    ILogger<BloodGroupService> logger)
        : BaseService(logger, currentUser), IBloodGroupService
{
    public Task<BaseResponse<BloodGroup>> Add(BloodGroupModel bg, CancellationToken cancellationToken)
        => Execute(() =>{ 
            var entity = new BloodGroup
            {
                BloodGroupName = bg.BloodGroupName,
            };
            return bloodGroupRepository.Add(entity, cancellationToken); });

    public Task<BaseResponse<BloodGroup>> Update(BloodGroupModel bg, CancellationToken cancellationToken)
        => Execute(async () =>{ 
            var entity = await bloodGroupRepository.GetDetail(bg.Id, cancellationToken);
            entity.BloodGroupName = bg.BloodGroupName;  
            return await bloodGroupRepository.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<BloodGroup>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => bloodGroupRepository.Remove(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<BloodGroup>>> List(CancellationToken cancellationToken)
        => Execute(() => bloodGroupRepository.List(cancellationToken));

    public Task<BaseResponse<BloodGroup>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => bloodGroupRepository.GetDetail(id, cancellationToken));
}

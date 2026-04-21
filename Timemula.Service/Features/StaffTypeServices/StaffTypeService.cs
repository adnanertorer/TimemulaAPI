using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.StaffTypeRepositories;
using Timemula.Application.Services.Features.StaffTypeServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.StaffTypeServices;

public class StaffTypeService(
    IStaffTypeRepository repo,
    ILogger<StaffTypeService> logger,
    ICurrentUser currentUser)
        : BaseService(logger, currentUser), IStaffTypeService
{
    public Task<BaseResponse<StaffType>> Add(StaffTypeModel staffType, CancellationToken cancellationToken)
        => Execute(() => repo.Add(Map(staffType), cancellationToken));

    public Task<BaseResponse<StaffType>> Update(StaffTypeModel staffType, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var entity = await repo.GetDetail(staffType.Id, cancellationToken);
            entity.IsActive = staffType.IsActive;
            entity.StaffTypeName = staffType.StaffTypeName;
            return await repo.Update(entity, cancellationToken);
        });

    public Task<BaseResponse<StaffType>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<IEnumerable<StaffType>>> List(CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, cancellationToken));

    public Task<BaseResponse<StaffType>> GetDetail(long id, CancellationToken cancellationToken)
        => Execute(() => repo.GetDetail(id, cancellationToken));

    private static StaffType Map(StaffTypeModel staffType) => new()
    {
        Id = staffType.Id,
        IsActive = staffType.IsActive,
        StaffTypeName = staffType.StaffTypeName,
        CreatedAt = staffType.CreatedAt,
        CreatedBy = staffType.CreatedBy
    };
}

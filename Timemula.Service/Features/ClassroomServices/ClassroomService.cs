using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ClassroomRepositories;
using Timemula.Application.Services.Features.ClassroomServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.ClassroomServices;

public class ClassroomService(
    IClassroomRepository repo,
    ICurrentUser currentUser,
    ILogger<ClassroomService> logger) : BaseService(logger, currentUser), IClassroomService
{
    public Task<BaseResponse<Classroom>> Add(ClassroomModel classroom, CancellationToken cancellationToken)
    {
        var entity = new Classroom()
        {
            ClassromName = classroom.ClassromName,
            Quta = classroom.Quta,
            IsActive = true,
            IsDeleted = false
        };

        return Execute(() => repo.Add(entity, cancellationToken));
    }

    public Task<BaseResponse<Classroom>> Update(ClassroomModel classroom, CancellationToken cancellationToken)
        => Execute(async () => {
            var entity = await repo.GetDetail(classroom.Id, cancellationToken);
            entity.ClassromName = classroom.ClassromName;
            entity.Quta = classroom.Quta;
            return await repo.Update(entity, cancellationToken); });

    public Task<BaseResponse<Classroom>> Remove(long id, CancellationToken cancellationToken)
        => Execute(() => repo.Remove(id, cancellationToken));

    public Task<BaseResponse<Paginate<Classroom>>> List(PageRequest pageRequest, CancellationToken cancellationToken)
        => Execute(() => repo.List(CompanyId, pageRequest, cancellationToken));

    public Task<BaseResponse<Classroom>> GetDetail(long id, CancellationToken cancellationToke)
        => Execute(() => repo.GetDetail(id, cancellationToke));

    public Task<BaseResponse<StatusResource>> IsExists(string name, CancellationToken cancellationToken)
        => Execute(() => repo.IsExist(name, CompanyId, cancellationToken));

    public Task<BaseResponse<StatusResource>> IsExists(long categoryId, CancellationToken cancellationToke)
        => Execute(() => repo.IsExist(categoryId, cancellationToke));
}

using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ClassroomRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ClassroomRepositories;

public class ClassroomRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IClassroomRepository
{
    public async Task<Classroom> Add(Classroom classroom, CancellationToken cancellationToken)
    {
        await _context.Classrooms.AddAsync(classroom, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return classroom;
    }

    public async Task<Classroom> Update(Classroom classroom, CancellationToken cancellationToken)
    {
        _context.Classrooms.Update(classroom);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return classroom;
    }

    public async Task<Classroom> Remove(long id, CancellationToken cancellationToken)
    {
        var classroom = await GetDetail(id, cancellationToken);
        _context.Classrooms.Remove(classroom);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return classroom;
    }

    public async Task<Paginate<Classroom>> List(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.Classrooms
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Classroom> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Classrooms.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<StatusResource> IsExist(string name, long companyId, CancellationToken cancellationToken)
    {
        var isExist = await _context.Classrooms
            .AsNoTracking()
            .AnyAsync(i => i.ClassromName == name
            && i.CompanyId == companyId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExist(long id, CancellationToken cancellationToken)
    {
        var isExist = await _context.Classrooms
        .AsNoTracking()
             .AnyAsync(i => i.Id == id, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }
}
using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ClassroomRepositories;
using Timemula.Application.Repositories.PackageClassroomRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.PackageClassroomRepositories;

public class PackageClassroomRepository(TimemulaDbContext context, IUnitOfWork unitOfWork, IClassroomRepository classroomRepository) : BaseRepository(context, unitOfWork), IPackageClassroomRepository
{
    public async Task<PackageClassroom> Add(PackageClassroom resource, CancellationToken cancellationToken)
    {
        await _context.PackageClassrooms.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<PackageClassroom> AddSetup(ClassroomForLessonModel resource, CancellationToken cancellationToken)
    {
        var classroomTemp = new Classroom
        {
            ClassromName = resource.Classroom.ClassromName,
            IsActive = true,
            Quta = resource.Classroom.Quta
        };

        var classroom = await classroomRepository.Add(classroomTemp, cancellationToken);

        var packageClassroomTemp = new PackageClassroom
        {
            ClassroomId = classroom.Id,
            LessonId = resource.Lesson.LessonId,
            MaxCapacity = resource.Lesson.MaxCapacity,
            MinCapacity = resource.Lesson.MinCapacity,
            Priority = 1
        };

        await _context.AddAsync(packageClassroomTemp, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return packageClassroomTemp;

    }

    public async Task<PackageClassroom> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.PackageClassrooms.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<StatusResource> IsExists(long lessonId, long classroomId, long companyId, CancellationToken cancellationToken)
    {
       var isExists = await _context.PackageClassrooms
            .AsNoTracking()
            .AnyAsync(i=>i.LessonId == lessonId && i.ClassroomId == classroomId
            && i.CompanyId == companyId, cancellationToken);

        return new StatusResource
        {
            Status = isExists,
            StatusInt = isExists ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExists(long id, CancellationToken cancellationToken)
    {
        var isExists = await _context.PackageClassrooms
            .AsNoTracking()
            .AnyAsync(i => i.Id == id, cancellationToken);

        return new StatusResource
        {
            Status = isExists,
            StatusInt = isExists ? 1 : 0
        };
    }

    public async Task<Paginate<PackageClassroom>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.PackageClassrooms
            .Include(i=>i.Classroom)
            .Include(i=>i.Lesson)
            .Include(i=>i.Lesson).ThenInclude(l => l.Category)
            .Include(i=>i.Lesson).ThenInclude(l => l.SubCategory)
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<PackageClassroom> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.PackageClassrooms.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<PackageClassroom> Update(PackageClassroom resource, CancellationToken cancellationToken)
    {
        _context.PackageClassrooms.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}

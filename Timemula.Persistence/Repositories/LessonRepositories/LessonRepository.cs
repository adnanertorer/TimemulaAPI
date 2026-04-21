using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.LessonRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.LessonRepositories;

public class LessonRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ILessonRepository
{
    public async Task<Lesson> Add(Lesson resource, CancellationToken cancellationToken)
    {
        await _context.Lessons.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Lesson> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Lessons.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<Lesson>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.Lessons
             .Include(i => i.Category)
             .Include(i => i.SubCategory)
             .AsNoTracking()
             .Where(i => i.CompanyId == companyId)
             .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<Lesson>> ListByCategory(PageRequest pageRequest, long categoryId, long subCategoryId, long companyId, CancellationToken cancellationToken)
    {
        return await _context.Lessons
            .Include(i=>i.Category)
            .Include(i=>i.SubCategory)
            .AsNoTracking()
            .Where(i => i.CategoryId == categoryId &&
                                                  i.SubCategoryId == subCategoryId && 
                                                                     i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Lesson> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.Lessons.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Lesson> Update(Lesson resource, CancellationToken cancellationToken)
    {
        var lesson = await GetDetail(resource.Id, cancellationToken);
        lesson.LessonName = resource.LessonName;
        lesson.CategoryId = resource.CategoryId;
        lesson.SubCategoryId = resource.SubCategoryId;
        lesson.LessonPhoto = resource.LessonPhoto;
        _context.Lessons.Update(lesson);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return lesson;
    }

    public async Task<StatusResource> IsExist(string name, long categoryId, long subCategoryId, long companyId, CancellationToken cancellationToken)
    {
        var isExist = await _context.Lessons
            .AsNoTracking()
            .AnyAsync(i => i.LessonName == name
            && i.CompanyId == companyId 
            && i.CategoryId == categoryId 
            && i.SubCategoryId == subCategoryId, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExist(long id, CancellationToken cancellationToken)
    {
        var isExist = await _context.Lessons
        .AsNoTracking()
             .AnyAsync(i => i.Id == id, cancellationToken);

        return new StatusResource
        {
            Status = isExist,
            StatusInt = isExist ? 1 : 0
        };
    }
}

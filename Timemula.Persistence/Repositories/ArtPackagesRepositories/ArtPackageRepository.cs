using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ArtPackagesRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ArtPackagesRepositories;

public class ArtPackageRepository(TimemulaDbContext context, IUnitOfWork unitOfWork)
    : BaseRepository(context, unitOfWork), IArtPackageRepository
{
    public async Task<LessonPackage> Add(LessonPackageModel resource, CancellationToken cancellationToken)
    {
        var package = new LessonPackage()
        {
            LessonPackageName = resource.ArtPackageName,
            CategoryId = resource.CategoryId,
            Description = resource.Description,
            Discount = resource.Discount,
            Duration = resource.Duration,
            IsActive = resource.IsActive,
            LessonId = resource.LessonId,
            MaxCapacity = resource.MaxCapacity,
            ParticipantId = resource.ParticipantId,
            ParticipantTypeId = resource.ParticipantTypeId,
            SeanceCount = resource.SeanceCount,
            SeancePrice = resource.SeancePrice,
            SubCategoryId = resource.SubCategoryId,
            UnitPrice = resource.UnitPrice
        };

        await _context.ArtPackages.AddAsync(package, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return package;
    }

    public async Task<LessonPackage> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<LessonPackage>> List(long categoryId, long subCategoryId, long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.ArtPackages
            .AsNoTracking()
            .Where(i=>i.CategoryId == categoryId 
                      && i.SubCategoryId == subCategoryId 
                      && i.CompanyId == companyId)
            .OrderBy(i => i.LessonPackageName).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<LessonPackage>> ListAll(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.ArtPackages
            .AsNoTracking()
            .Include(i=>i.Category)
            .Include(i=>i.SubCategory)
            .Include(i=>i.Lesson)
            .Include(i=>i.ParticipantType)
            .Include(i=>i.Participant)
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i => i.Category.CategoryName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<LessonPackage>> ListByLesson(long lessonId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        return await _context.ArtPackages
            .Include(i=>i.Participant)
            .Include(i=>i.Lesson)
            .AsNoTracking()
            .Where(i => i.LessonId == lessonId)
            .OrderBy(i=>i.LessonPackageName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<LessonPackage> Remove(long id, CancellationToken cancellationToken)   
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.ArtPackages.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<LessonPackage> Update(LessonPackage resource, CancellationToken cancellationToken)
    {
        _context.ArtPackages.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
    
    public async Task<Paginate<EarningPackageDto>> GetEarningPackage(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var result = await (
            from at in _context.AccountingTransactions
            join acl in _context.ActualCustomerLessons
                on at.RelatingId equals acl.UnicStrId
            join ap in _context.ArtPackages
                on acl.LessonPackageId equals ap.Id
            join cat in _context.Categories
                on ap.CategoryId equals cat.Id
            join sub in _context.SubCategories
                on new { subCategoryId = ap.SubCategoryId, categoryId = cat.Id } equals new { subCategoryId = sub.Id, categoryId = sub.CategoryId }
            join lesson in _context.Lessons
                 on ap.LessonId equals lesson.Id
            where lesson.CategoryId == cat.Id && lesson.SubCategoryId == sub.Id && at.CompanyId == companyId
            group new { at, acl, ap, cat, sub, lesson } by new
            {
                at.RelatingId,
                at.Debt,
                acl.LessonPackageId,
                ap.CategoryId,
                ap.SubCategoryId,
                ap.LessonPackageName,
                cat.CategoryName,
                sub.SubCategoryName,
                lesson.LessonName,
                at.CreatedBy
            }
            into g
            select new EarningPackageDto
            {
                RelatingId = g.Key.RelatingId,
                Debt = g.Key.Debt,
                LessonPackageId = g.Key.LessonPackageId,
                LessonPackageName = g.Key.LessonPackageName,
                CategoryId = g.Key.CategoryId,
                CategoryName = g.Key.CategoryName,
                SubCategoryId = g.Key.SubCategoryId,
                SubCategoryName = g.Key.SubCategoryName,
                LessonName = g.Key.LessonName,
                CreatedBy = g.Key.CreatedBy
            }
        ).OrderByDescending(i => i.Debt).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        return result;
    }
}

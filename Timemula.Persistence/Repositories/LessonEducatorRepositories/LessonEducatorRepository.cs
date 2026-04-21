using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.LessonEducatorRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.LessonEducatorRepositories;

public class LessonEducatorRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ILessonEducatorRepository
{
    public async Task<LessonEducator> Add(LessonEducator resource, CancellationToken cancellationToken)
    {
        await _context.LessonsEducators.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<LessonEducator> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.LessonsEducators.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<EducatorLessonCurrentResource>> GetEducatorLessons(long educatorId, long companyId, CancellationToken cancellationToken)
    {
        //18.07.2022 8.08.2022 - 14.07.2022 5.08.2022 
        var list = new List<EducatorLessonCurrentResource>();
        var customers = new List<Customer>();

        var query = from cl in _context.CustomerLessons
                    join s in _context.Staffs on cl.EducatorId equals s.Id
                    join ap in _context.ArtPackages on cl.LessonPackageId equals ap.Id
                    join l in _context.Lessons on cl.LessonId equals l.Id
                    join c in _context.Classrooms on cl.ClassroomId equals c.Id
                    join cpbi in _context.CustomerPackageBasicInfos on s.Id equals cpbi.StaffId
                    where s.IsActive == true && s.IsTeacher == true 
                    group new { cl, s, ap, l, c, cpbi } by new
                    {
                        s.Id,
                        s.Name,
                        s.Surname,
                        l.LessonName,
                        cl.LessonPackageId,
                        ap.LessonPackageName,
                        c.ClassromName,
                        cl.ClassroomId,
                        s.IsActive,
                        s.IsTeacher,
                        cl.LessonId,
                        s.CreatedBy,
                        l.LessonPhoto,
                        s.CompanyId
                    } into g
                    select new EducatorCurrentLessonsModel
                    {
                        Id = g.Key.Id,
                        IsActive = g.Key.IsActive,
                        Name = g.Key.Name,
                        Surname = g.Key.Surname,
                        IsTeacher = g.Key.IsTeacher,
                        LessonName = g.Key.LessonName,
                        LessonPackageId = g.Key.LessonPackageId,
                        LessonPackageName = g.Key.LessonPackageName,
                        ClassromName = g.Key.ClassromName,
                        ClassroomId = g.Key.ClassroomId,
                        LessonId = g.Key.LessonId,
                        FirstLessonDate = g.Min(x => x.cpbi.StartDate),
                        LastLessonDate = g.Max(x => x.cpbi.FinishDate),
                        CreatedBy = g.Key.CreatedBy,
                        LessonPhoto = g.Key.LessonPhoto,
                        CompanyId = g.Key.CompanyId
                    };

        var result = await query
            .AsNoTracking()
            .Where(i=>i.CompanyId == companyId && i.Id == educatorId)
            .ToListAsync(cancellationToken);
        
        foreach (var item in result)
        {
            var resource = new EducatorLessonCurrentResource
            {
                LessonPackageId = item.LessonPackageId,
                LessonPackageName = item.LessonPackageName,
                ClassromName = item.ClassromName,
                ClassroomId = item.ClassroomId,
                FirstLessonDate = item.FirstLessonDate,
                Id = item.Id,
                IsActive = item.IsActive,
                IsTeacher = item.IsTeacher,
                LastLessonDate = item.LastLessonDate,
                LessonId = item.LessonId,
                LessonName = item.LessonName,
                Name = item.Name,
                Surname = item.Surname,
                LessonPhoto = item.LessonPhoto
            };
            
            var totalCustomerList = await _context.CustomerPackageBasicInfos
                .AsNoTracking()
                .Where(i => 
                    i.LessonPackageId == item.LessonPackageId && 
                    i.ClassroomId == item.ClassroomId && 
                    i.StaffId == item.Id &&
                    i.CompanyId == companyId)
                .ToListAsync(cancellationToken);
            
            foreach (var itemCustomer in totalCustomerList)
            {
                var customer = await _context.Customers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.Id == itemCustomer.CustomerId, cancellationToken);
                
                if(null != customer)
                {
                    customers.Add(customer);
                }
            }
            resource.Customers = customers;
            resource.TotalCustomer = totalCustomerList.Count;

            var list1 = await _context.CustomerPackageBasicInfos
                .Include(i => i.Customer)
                .Include(i => i.LessonPackage)
                .Include(i => i.Classroom)
                .Include(i => i.Staff)
                .Include(i => i.LessonPackage).ThenInclude(a => a.Category)
                .Include(i => i.LessonPackage).ThenInclude(a => a.SubCategory)
                .AsNoTracking()
                .Where(i =>
                    i.LessonPackageId == item.LessonPackageId &&
                    i.ClassroomId == item.ClassroomId &&
                    i.StaffId == item.Id &&
                    i.CompanyId == companyId)
                .Where(i => i.StartDate >= item.FirstLessonDate)
                .ToListAsync(cancellationToken);
            
            var list2 = list1
                .Where(i => i.FinishDate <= item.LastLessonDate)
                .ToList();
            
            resource.CustomerPackageBasicInfos = list2;

            var customerLessonList = await _context.CustomerLessons
                .Include(i => i.Lesson)
            .Include(i => i.LessonPackage)
            .Include(i => i.Customer)
            .Include(i => i.Classroom)
            .Include(i => i.Staff)
                .AsNoTracking().
                Where(i =>
                    i.LessonPackageId == item.LessonPackageId &&
                    i.ClassroomId == item.ClassroomId &&
                    i.EducatorId == item.Id &&
                    i.IsDone == false &&
                    i.CompanyId == companyId)
                .ToListAsync(cancellationToken);
            
            resource.CustomerLessons = customerLessonList;
            list.Add(resource);
        } 
        return list;
    }

    public async Task<IEnumerable<EducatorLessonSessionModel>> GetEducatorPackageSessions(string unicStrId, long companyId, CancellationToken cancellationToken)
    {
        var result = await (
            from cl in _context.CustomerLessons
            join s in _context.Staffs on cl.EducatorId equals s.Id
            join ap in _context.ArtPackages on cl.LessonPackageId equals ap.Id
            join l in _context.Lessons on cl.LessonId equals l.Id
            join c in _context.Classrooms on cl.ClassroomId equals c.Id
            join pc in _context.PackageClassrooms on new { cl.ClassroomId, cl.LessonId } equals new { pc.ClassroomId, pc.LessonId }
            select new EducatorLessonSessionModel
            {
                ArtPackageId = cl.LessonPackageId,
                ClassroomId = cl.ClassroomId,
                EducatorId = cl.EducatorId,
                StartDate = cl.StartDate,
                FinishDate = cl.FinishDate,
                UnicStrId = cl.UnicStrId,
                EducatorName = s.Name + " " + s.Surname,
                ArtPackageName = ap.LessonPackageName,
                LessonName = l.LessonName,
                TotalCustomer = _context.CustomerLessons
                    .Where(x => x.UnicStrId == cl.UnicStrId)
                    .Select(x => x.CustomerId)
                    .Distinct()
                    .Count(),
                ClassromName = c.ClassromName,
                Quta = c.Quta,
                MinCapacity = pc.MinCapacity,
                MaxCapacity = pc.MaxCapacity,
                Priority = pc.Priority,
                CreatedBy = cl.CreatedBy,
                CompanyId = cl.CompanyId
            }).ToListAsync(cancellationToken);

        return result
            .Where(i => i.UnicStrId.Equals(unicStrId) && i.CompanyId == companyId)
            .OrderBy(i => i.StartDate);
    }

    public async Task<StatusResource> IsExists(long lessonId, long educatorId, long companyId, CancellationToken cancellationToken)
    {
        var result = await _context.LessonsEducators
            .AsNoTracking()
            .AnyAsync(
            i => i.LessonId == lessonId && i.StaffId == educatorId && i.CompanyId == companyId,
                cancellationToken);

        return new StatusResource
        {
            Status = result,
            StatusInt = result ? 1 : 0
        };
    }

    public async Task<StatusResource> IsExists(long id, CancellationToken cancellationToken)
    {
        var result = await _context.LessonsEducators
             .AsNoTracking()
             .AnyAsync(
             i => i.Id == id,
                 cancellationToken);

        return new StatusResource
        {
            Status = result,
            StatusInt = result ? 1 : 0
        };
    }

    public async Task<Paginate<LessonEducator>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.LessonsEducators
            .AsNoTracking()
            .Include(i=>i.Staff)
            .Include(i => i.Lesson)
            .Include(i => i.Lesson).ThenInclude(i => i.Category)
            .Include(i => i.Lesson).ThenInclude(i => i.SubCategory)
            .Where(i=>i.CompanyId == companyId)
            .OrderBy(i=>i.Staff.Name)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<LessonEducator>> ListGetByLesson(PageRequest pageRequest, long lessonId, CancellationToken cancellationToken)
    {
        return await _context.LessonsEducators
            .Include(i=>i.Staff)
            .Include(i=>i.Lesson)
            .AsNoTracking()
            .Where(i=>i.LessonId == lessonId)
            .OrderBy(i => i.Lesson.LessonName)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<LessonEducator> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.LessonsEducators.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<LessonEducator> Update(LessonEducator resource, CancellationToken cancellationToken)
    {
        var lessonEducator = await _context.LessonsEducators.FirstOrDefaultAsync(i => i.Id == resource.Id, cancellationToken);
        _context.Entry(lessonEducator).State = EntityState.Detached;
        lessonEducator.LessonId = resource.LessonId;
        lessonEducator.StaffId = resource.StaffId;
        lessonEducator.SeansPrice = resource.SeansPrice;
        
        _context.LessonsEducators.Update(lessonEducator);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}

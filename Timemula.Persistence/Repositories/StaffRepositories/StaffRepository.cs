using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.StaffRepositories;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.StaffRepositories;

public class StaffRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IStaffRepository
{
    public async Task<Staff> Add(StaffModel staff, CancellationToken cancellationToken)
    {
        if(staff.StaffTypeId == (int)StaffTypeEnum.Educator)
            staff.IsTeacher = true;

        var model = new Staff
        {
            Address = staff.Address,
            BirthDate = staff.BirthDate,
            CallenderOrder = staff.CalendarOrder,
            Email = staff.Email,
            Gsm = staff.Gsm,
            IdentityNumber = staff.IdentityNumber,
            IsActive = staff.IsActive,
            IsTeacher = staff.IsTeacher,
            Name = staff.Name,
            SalaryAmount = staff.SalaryAmount,
            SalaryTypeId = staff.SalaryTypeId,
            StaffTypeId = staff.StaffTypeId,
            Surname = staff.Surname,
            WorkFinishDateTime = staff.WorkFinishDateTime,
            WorkStarDateTime = staff.WorkStarDateTime,
        };
        
        await _context.Staffs.AddAsync(model, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<Staff> Update(StaffModel staff, CancellationToken cancellationToken)
    {
        var model = await GetDetail(staff.Id, cancellationToken);
        model.Surname = staff.Surname;
        model.CallenderOrder = staff.CalendarOrder;
        model.Address = staff.Address;
        model.IdentityNumber = staff.IdentityNumber;
        model.BirthDate = staff.BirthDate;
        model.Email = staff.Email;
        model.Gsm = staff.Gsm;
        model.IsActive = staff.IsActive;
        model.IsTeacher = staff.IsTeacher;
        model.Name = staff.Name;
        model.SalaryAmount = staff.SalaryAmount;
        model.StaffTypeId = staff.StaffTypeId;
        model.WorkFinishDateTime = staff.WorkFinishDateTime;
        model.WorkStarDateTime = staff.WorkStarDateTime;
        model.SalaryTypeId = staff.SalaryTypeId;

        _context.Staffs.Update(model);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return model;
    }

    public async Task<Staff> Remove(long id, CancellationToken cancellationToken)
    {
        var staff = await GetDetail(id, cancellationToken);
        _context.Staffs.Remove(staff);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return staff;
    }

    public async Task<IEnumerable<Staff>> List(long companyId, CancellationToken cancellationToken)
    {
        return await _context.Staffs
            .AsNoTracking()
            .Include(i=>i.StaffType)
            .Include(i=>i.SalaryType)
            .Where(i=>i.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Staff>> EducatorList(long companyId, CancellationToken cancellationToken)
    {
        return await _context.Staffs
            .AsNoTracking()
            .Include(i=>i.StaffType)
            .Include(i=>i.SalaryType)
            .Include(i=>i.LessonEducators)
            .Where(i=>i.StaffTypeId == (int)StaffTypeEnum.Educator && i.CompanyId == companyId)
            .OrderBy(i=>i.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Staff> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.Staffs.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<EducatorStudentModel>> EducatorStudents(long educatorId, long packageId, 
        DateTime startDate, DateTime finishDate, long companyId, CancellationToken cancellationToken)
    {

        var grouped = await _context.ActualCustomerLessons
      .AsNoTracking()
      .Where(x =>
          x.CompanyId == companyId &&
          x.EducatorId == educatorId &&
          x.LessonPackageId == packageId)
      .GroupBy(x => new { x.CustomerId, x.LessonPackageId, x.EducatorId, x.UnicStrId })
      .Select(g => new
      {
          g.Key.CustomerId,
          g.Key.LessonPackageId,
          g.Key.EducatorId,
          g.Key.UnicStrId,
          MinStartDate = g.Min(x => x.StartDate),
          MaxFinishDate = g.Max(x => x.FinishDate)
      })
      .Where(x => x.MinStartDate >= startDate && x.MaxFinishDate >= finishDate)
      .ToListAsync(cancellationToken);

        var customerIds = grouped.Select(x => x.CustomerId).Distinct().ToList();
        var educatorIds = new List<long> { educatorId };

        var customers = await _context.Customers
            .AsNoTracking()
            .Where(x => customerIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var artPackages = await _context.ArtPackages
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.SubCategory)
            .Include(x => x.Participant)
            .Where(x => x.Id == packageId)
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var educators = await _context.Staffs
            .AsNoTracking()
            .Where(x => educatorIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var result = grouped.Select(x =>
        {
            var customer = customers.TryGetValue(x.CustomerId, out var cust) ? cust : null;
            var artPackage = artPackages.TryGetValue(x.LessonPackageId, out var pkg) ? pkg : null;
            var educator = educators.TryGetValue(x.EducatorId, out var staff) ? staff : null;

            return new EducatorStudentModel
            {
                CustomerId = x.CustomerId,
                LessonPackageId = x.LessonPackageId,
                EducatorId = x.EducatorId,
                UnicStrId = x.UnicStrId,
                MinStartDate = x.MinStartDate,
                MaxFinishDate = x.MaxFinishDate,
                CompanyId = companyId,

                LessonPackageName = artPackage?.LessonPackageName,
                ParticipantTypeId = artPackage?.ParticipantTypeId,
                ParticipantName = artPackage?.Participant?.ParticipantName,
                CategoryName = artPackage?.Category?.CategoryName,
                SubCategoryName = artPackage?.SubCategory?.SubCategoryName,

                CitizenIdentityNumber = customer?.CitizenIdentityNumber,
                CustomerName = customer?.Name,
                CustomerSurname = customer?.Surname,
                Gsm = customer?.Gsm,

                EducatorName = educator != null ? $"{educator.Name} {educator.Surname}" : null
            };
        })
        .OrderBy(x => x.CustomerName)
        .ToList();

        return result;
    }


    public async Task<StatusResource> IsExists(string name, string surname, long companyId, CancellationToken cancellationToken)
    {
        var status = await _context
            .Staffs.AsNoTracking()
            .AnyAsync(i => i.Name == name
            && i.Surname == surname
            && i.CompanyId == companyId, cancellationToken);

        if (status)
        {
            return new StatusResource
            {
                Status = true,
                StatusInt = 1
            };
        }
        return new StatusResource
        {
            Status = false,
            StatusInt = 0
        };
    }
}
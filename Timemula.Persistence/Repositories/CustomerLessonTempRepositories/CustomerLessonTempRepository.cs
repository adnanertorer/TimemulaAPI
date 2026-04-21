using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Repositories.CustomerLessonTempRepositories;
using Timemula.Application.Security;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.CustomerLessonTempRepositories;

public class CustomerLessonTempRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), ICustomerLessonTempRepository
{
    public async Task<CustomerDay> AddCustomerDay(CustomerDay customerDay, CancellationToken cancellationToken)
    {
        await _context.CustomerDays.AddAsync(customerDay, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return customerDay;
    }

    public async Task<CustomerLessonsTemp> Add(CustomerLessonsTemp resource, CancellationToken cancellationToken)
    {
        await _context.CustomerLessonsTemps.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<IEnumerable<CustomerLessonsTemp>> AddRange(List<CustomerLessonsTemp> resource, CancellationToken cancellationToken)
    {
        if (resource == null || resource.Count == 0)
            throw new ArgumentException("resource boş olamaz.", nameof(resource));

        var first = resource[0];
        var createdBy = first.CreatedBy;

        var educatorClassroom = await _context.EducatorClassrooms.FirstOrDefaultAsync(i =>
         i.EducatorId == first.EducatorId &&
         i.ClassroomId == first.ClassroomId, cancellationToken);

        var classroom = await _context.Classrooms.FindAsync(new object[] { first.ClassroomId }, cancellationToken);

        if (educatorClassroom is null)
        {
            if (classroom != null)
            {
                var eduClassroom = new EducatorClassroom
                {
                    ClassroomCapacity = classroom.Quta,
                    ClassroomId = first.ClassroomId,
                    EducatorId = first.EducatorId,
                    IsDeleted = false
                };

                await _context.EducatorClassrooms.AddAsync(eduClassroom, cancellationToken);
            }

            await _unitOfWork.ComplateAsync(cancellationToken);

            educatorClassroom = await _context.EducatorClassrooms.FirstOrDefaultAsync(i =>
             i.EducatorId == first.EducatorId &&
             i.ClassroomId == first.ClassroomId, cancellationToken);

        }

        var unicKey = Encryptor.RandomString(50);

        var basicInfo = new CustomerPackageBasicInfoTemp()
        {
            ArtPackageId = resource[0].LessonPackageId,
            ClassroomId = resource[0].ClassroomId,
            CreatedAt = resource[0].CreatedAt,
            CreatedBy = resource[0].CreatedBy,
            FinishDate = resource.Max(i => i.FinishDate),
            StaffId = resource[0].EducatorId,
            StartDate = resource.Min(i => i.StartDate),
            UnicKey = unicKey
        };

        await _context.CustomerPackageBasicInfoTemps.AddAsync(basicInfo, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        if (null != educatorClassroom)
        {
            if (educatorClassroom.CurrentPersonCount < educatorClassroom.ClassroomCapacity)
            {
                educatorClassroom.CurrentPersonCount += 1;
                _context.EducatorClassrooms.Update(educatorClassroom);
                await _unitOfWork.ComplateAsync(cancellationToken);
            }
        }

        foreach (var item in resource)
        {
            item.UnicKey = unicKey;

        }
        await _context.CustomerLessonsTemps.AddRangeAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CustomerLessonsTemp> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessonsTemps.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<CustomerLessonsTemp>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessonsTemps
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<CustomerLessonsTemp> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken: cancellationToken);
        _context.CustomerLessonsTemps.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }
}

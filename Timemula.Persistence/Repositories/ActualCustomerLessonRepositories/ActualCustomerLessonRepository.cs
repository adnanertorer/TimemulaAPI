using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.MapperExtensions;
using Timemula.Application.Repositories.ActualCustomerLessonRepositories;
using Timemula.Application.Security;
using Timemula.Domain;
using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.ActualCustomerLessonRepositories;

public class ActualCustomerLessonRepository(
    TimemulaDbContext context,
    IUnitOfWork unitOfWork,
    IDateSlotService slotService,
    IEducatorAvailabilityService educatorService,
    ILessonConflictService conflictService,
    IClassroomCapacityService capacityService,
    IFilterResponseFactory responseFactory,
    ILogger<ActualCustomerLessonRepository> logger)
    : BaseRepository(context, unitOfWork), IActualCustomerLessonRepository
{
    public async Task<ActualCustomerLesson> Add(ActualForMoveResource resource, CancellationToken cancellationToken)
    {
        var currnetModel = await _context.ActualCustomerLessons
            .FirstOrDefaultAsync(i => i.Id == resource.OldId 
            && i.CompanyId == resource.CompanyId, cancellationToken)
         ?? throw new ArgumentException("Kaynak (old) bulunamadı.", nameof(resource.OldId));

        if (resource.NewId.HasValue && resource.NewId != 0)
        {
            var model = await _context.ActualCustomerLessons
                .FirstOrDefaultAsync(i => i.Id == resource.NewId.Value
                && i.CompanyId == resource.CompanyId, cancellationToken)
                ?? throw new ArgumentException("Hedef (new) bulunamadı.", nameof(resource.NewId));

            currnetModel.LessonPackageId = model.LessonPackageId;
            currnetModel.ClassroomId = model.ClassroomId;
            currnetModel.EducatorId = model.EducatorId;
            currnetModel.FinishDate = model.FinishDate;
            currnetModel.IsDone = model.IsDone;
            currnetModel.IsMoved = true;
            currnetModel.StartDate = model.StartDate;
            _context.ActualCustomerLessons.Update(currnetModel);
            await _unitOfWork.ComplateAsync(cancellationToken);

            logger.LogInformation("ActualCustomerLesson with ID {OldId} moved to new values from ActualCustomerLesson with ID {NewId}.", resource.OldId, resource.NewId.Value);
        }
        else
        {
            currnetModel.StartDate = resource.StartDate;
            currnetModel.FinishDate = resource.FinishDate;
            currnetModel.EducatorId = resource.EducatorId;
            currnetModel.ClassroomId = resource.ClassroomId;
            currnetModel.IsMoved = true;
            _context.ActualCustomerLessons.Update(currnetModel);
            await _unitOfWork.ComplateAsync(cancellationToken);
            logger.LogInformation("ActualCustomerLesson with ID {OldId} updated with new date and educator values.", resource.OldId);
        }

        return currnetModel;
    }

    public async Task<ActualCustomerLesson> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.ActualCustomerLessons.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<ActualCustomerLessonMainModel>> List(long companyId, CancellationToken cancellationToken)
    {
        var baseData = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .Include(x => x.Lesson)
            .ToListAsync(cancellationToken);

        var artPackageIds = baseData.Select(x => x.LessonPackageId).Distinct().Cast<long>().ToList();
        var classroomIds = baseData.Select(x => x.ClassroomId).Distinct().Cast<long>().ToList();
        var lessonIds = baseData.Select(x => x.LessonId).Distinct().Cast<long>().ToList();

        var artPackages = await _context.ArtPackages
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Where(p => artPackageIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var classrooms = await _context.Classrooms
            .AsNoTracking()
            .Where(c => classroomIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.SubCategory)
            .Where(l => lessonIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        var result = baseData.Select(x =>
        {
            return x.FromActualCustomerLesson(artPackages, classrooms, lessons);
        }).ToList();

        return result;
    }

    public async Task<Paginate<ActualCustomerLessonMainModel>> ApprovedLessonsByEducator(long educatorId, 
        int index, int size, CancellationToken cancellationToken)
    {
        var basePaged = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Lesson)
            .Include(x => x.Staff)
            .Where(x => x.EducatorId == educatorId && x.IsDone)
            .OrderByDescending(x => x.StartDate)
            .ToPaginateAsync(index, size, cancellationToken);

        if (basePaged.Items.Count == 0)
        {
            return new Paginate<ActualCustomerLessonMainModel>
            {
                Size = basePaged?.Size ?? size,
                Index = basePaged?.Index ?? index,
                Count = basePaged?.Count ?? 0,
                Pages = basePaged?.Pages ?? 0,
                Items = Array.Empty<ActualCustomerLessonMainModel>()
            };
        }

        var artPackageIds = basePaged.Items.Select(x => x.LessonPackageId).Where(id => id != 0).Distinct().Cast<long>().ToList();
        var classroomIds = basePaged.Items.Select(x => x.ClassroomId).Where(id => id != 0).Distinct().Cast<long>().ToList();
        var lessonIds = basePaged.Items.Select(x => x.LessonId).Where(id => id != 0).Distinct().Cast<long>().ToList();

        var artPackages = await _context.ArtPackages
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Where(p => artPackageIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var classrooms = await _context.Classrooms
            .AsNoTracking()
            .Where(c => classroomIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.SubCategory)
            .Where(l => lessonIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        var mappedItems = basePaged.Items
            .Select(x => x.FromActualCustomerLesson(artPackages, classrooms, lessons))
            .ToList();

        var result = new Paginate<ActualCustomerLessonMainModel>
        {
            Size = basePaged.Size,
            Index = basePaged.Index,
            Count = basePaged.Count,
            Pages = basePaged.Pages,
            Items = mappedItems
        };

        return result;
    }

    public async Task<Paginate<ActualCustomerLessonMainModel>> ListByPackage(long customerId, string unicStrId, int index, int size, CancellationToken cancellationToken)
    {
        var basePaged = await _context.ActualCustomerLessons
       .AsNoTracking()
       .Include(x => x.Customer)
       .Include(x => x.Lesson)
       .Include(x => x.Staff)
       .Include(x => x.LessonPackage)
       .Include(x => x.Classroom)
       .Where(x => x.Customer != null && x.Lesson != null &&
       x.Staff != null && x.LessonPackage != null && x.Classroom != null && x.CustomerId == customerId && x.UnicStrId == unicStrId)
       .OrderBy(x => x.StartDate)
       .ToPaginateAsync(index, size, cancellationToken);

        if (basePaged.Items.Count == 0)
        {
            return new Paginate<ActualCustomerLessonMainModel>
            {
                Size = basePaged?.Size ?? size,
                Index = basePaged?.Index ?? index,
                Count = basePaged?.Count ?? 0,
                Pages = basePaged?.Pages ?? 0,
                Items = Array.Empty<ActualCustomerLessonMainModel>()
            };
        }

        var artPackageIds = basePaged.Items.Select(x => x.LessonPackageId).Distinct().Cast<long>().ToList();
        var classroomIds = basePaged.Items.Select(x => x.ClassroomId).Distinct().Cast<long>().ToList();
        var lessonIds = basePaged.Items.Select(x => x.LessonId).Distinct().Cast<long>().ToList();

        var artPackages = await _context.ArtPackages
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Where(p => artPackageIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var classrooms = await _context.Classrooms
            .AsNoTracking()
            .Where(c => classroomIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.SubCategory)
            .Where(l => lessonIds.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, cancellationToken);

        var mappedItems = basePaged.Items
            .Select(x => x.FromActualCustomerLesson(artPackages, classrooms, lessons))
            .ToList();

        var result = new Paginate<ActualCustomerLessonMainModel>
        {
            Size = basePaged.Size,
            Index = basePaged.Index,
            Count = basePaged.Count,
            Pages = basePaged.Pages,
            Items = mappedItems
        };

        return result;
    }

    private class StartEnd
    {
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
    }

    public async Task<IEnumerable<FilterResponse>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        var responses = new List<FilterResponse>();
        var unicKey = Encryptor.RandomString(20);

        var lesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == resource.LessonId, cancellationToken);
        var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == resource.PackageId, cancellationToken);
        if (package == null || lesson == null)
            return responses;

        var seanceCount = package.SeanceCount;
        var duration = package.Duration ?? 0;
        var participantId = package.ParticipantId ?? 0;

        var slots = slotService.GenerateSlots(resource, seanceCount, duration);

        var classrooms = await _context.PackageClassrooms
            .Include(x => x.Classroom)
            .AsNoTracking()
            .Where(x => x.LessonId == resource.LessonId && x.CompanyId == resource.CompanyId)
            .OrderBy(x => x.Priority)
            .ToListAsync(cancellationToken);

        foreach (var classroomItem in classrooms)
        {
            foreach (var slot in slots)
            {
                var educatorOk = await educatorService.IsEducatorAvailable(
                    resource.EducatorId,
                    (int)slot.StartDate.DayOfWeek,
                    slot.StartDate.TimeOfDay,
                    slot.EndDate.TimeOfDay, cancellationToken
                );

                if (!educatorOk)
                {
                    responses.Add(responseFactory.BuildEducatorMismatchResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        lesson.LessonName,
                        unicKey
                    ));
                    continue;
                }

                var conflict = await conflictService.DetectConflict(
                    classroomItem.ClassroomId,
                    resource.LessonId,
                    slot.StartDate,
                    slot.EndDate,
                    duration, cancellationToken
                );

                if (conflict.HasConflict && !conflict.IsSameLesson)
                {
                    responses.Add(responseFactory.BuildDifferentLessonResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        conflict.ConflictingLesson ?? lesson.LessonName,
                        classroomItem.Classroom.Quta,
                        classroomItem.MaxCapacity,
                        0,
                        unicKey
                    ));

                    continue;
                }

                var capacity = await capacityService.CheckCapacity(
                    classroomItem.ClassroomId,
                    resource.LessonId,
                    slot.StartDate,
                    slot.EndDate,
                    duration,
                    resource.CustomerId,
                    participantId, cancellationToken
                );

                if (capacity.IsClosedGroup)
                {
                    responses.Add(responseFactory.BuildClosedGroupResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        capacity.ClassCapacity,
                        capacity.CustomerCount,
                        lesson.LessonName,
                        unicKey
                    ));
                    continue;
                }

                if (capacity.IsBelowMinimum)
                {
                    responses.Add(responseFactory.BuildMinimumConMismatchResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        capacity.ClassCapacity,
                        capacity.CustomerCount,
                        lesson.LessonName,
                        unicKey
                    ));
                    continue;
                }

                if (capacity.IsClassFull)
                {
                    responses.Add(responseFactory.BuildClassFullResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        capacity.ClassCapacity,
                        capacity.CustomerCount,
                        lesson.LessonName,
                        unicKey
                    ));
                    continue;
                }

                if (capacity.IsLessonFull)
                {
                    responses.Add(responseFactory.BuildLessonFullResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        capacity.LessonCapacity,
                        capacity.CustomerCount,
                        lesson.LessonName,
                        unicKey
                    ));
                    continue;
                }

                if (capacity.IsDifferentLesson)
                {
                    responses.Add(responseFactory.BuildDifferentLessonResponse(
                        classroomItem.ClassroomId,
                        classroomItem.Classroom.ClassromName,
                        slot,
                        capacity.LessonName ?? lesson.LessonName,
                        capacity.ClassCapacity,
                        capacity.LessonCapacity,
                        capacity.CustomerCount,
                        unicKey
                    ));
                    continue;
                }

                responses.Add(responseFactory.BuildAvailableResponse(
                    classroomItem.ClassroomId,
                    classroomItem.Classroom.ClassromName,
                    slot,
                    classroomItem.Priority,
                    classroomItem.Classroom.Quta,
                    capacity.CustomerCount,
                    classroomItem.MaxCapacity,
                    lesson.LessonName,
                    unicKey
                ));
            }
        }

        return responses;
    }

    public async Task<IEnumerable<FilterResponse>> ListByFilterMultiTimeForAdd(Domain.BusinessDtos.SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        var key = Encryptor.RandomString(20);
        var responses = new List<FilterResponse>();

        var lesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == resource.LessonId, cancellationToken);
        var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == resource.PackageId, cancellationToken);
        if (package == null || lesson == null)
            return responses;

        var seanceCount = package.SeanceCount + 1;
        var duration = package.Duration ?? 0;
        var participantId = package.ParticipantId ?? 0;

        var slots = slotService.GenerateSlots(resource, seanceCount, duration);

        var classrooms = await _context.PackageClassrooms
            .Include(x => x.Classroom)
            .AsNoTracking()
            .Where(x => x.LessonId == resource.LessonId && x.CompanyId == resource.CompanyId)
            .OrderBy(x => x.Priority)
            .ToListAsync(cancellationToken);

        foreach (var classroom in classrooms)
        {
            foreach (var slot in slots)
            {
                var educatorOk = await educatorService.IsEducatorAvailable(
                    resource.EducatorId,
                    (int)slot.StartDate.DayOfWeek,
                    slot.StartDate.TimeOfDay,
                    slot.EndDate.TimeOfDay, cancellationToken);

                if (!educatorOk)
                {
                    responses.Add(responseFactory.BuildEducatorMismatchResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        lesson.LessonName,
                        key
                    ));
                    continue;
                }

                var conflict = await conflictService.DetectConflict(
                    classroom.ClassroomId,
                    resource.LessonId,
                    slot.StartDate,
                    slot.EndDate,
                    duration, cancellationToken
                );

                if (conflict.HasConflict && !conflict.IsSameLesson)
                {
                    responses.Add(responseFactory.BuildDifferentLessonResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        conflict.ConflictingLesson ?? lesson.LessonName,
                        classroom.Classroom.Quta,
                        classroom.MaxCapacity,
                        0,
                        key
                    ));
                    continue;
                }

                var cap = await capacityService.CheckCapacity(
                    classroom.ClassroomId,
                    resource.LessonId,
                    slot.StartDate,
                    slot.EndDate,
                    duration,
                    resource.CustomerId,
                    participantId, cancellationToken
                );

                if (cap.IsClosedGroup)
                {
                    responses.Add(responseFactory.BuildClosedGroupResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        cap.ClassCapacity,
                        cap.CustomerCount,
                        lesson.LessonName,
                        key
                    ));
                    continue;
                }

                if (cap.IsBelowMinimum)
                {
                    responses.Add(responseFactory.BuildMinimumConMismatchResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        cap.ClassCapacity,
                        cap.CustomerCount,
                        lesson.LessonName,
                        key
                    ));
                    continue;
                }

                if (cap.IsClassFull)
                {
                    responses.Add(responseFactory.BuildClassFullResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        cap.ClassCapacity,
                        cap.CustomerCount,
                        lesson.LessonName,
                        key
                    ));
                    continue;
                }

                if (cap.IsLessonFull)
                {
                    responses.Add(responseFactory.BuildLessonFullResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        cap.LessonCapacity,
                        cap.CustomerCount,
                        lesson.LessonName,
                        key
                    ));
                    continue;
                }

                if (cap.IsDifferentLesson)
                {
                    responses.Add(responseFactory.BuildDifferentLessonResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        cap.LessonName ?? lesson.LessonName,
                        cap.ClassCapacity,
                        cap.LessonCapacity,
                        cap.CustomerCount,
                        key
                    ));
                    continue;
                }

                if (cap.IsAvailable)
                {
                    responses.Add(responseFactory.BuildAvailableResponse(
                        classroom.ClassroomId,
                        classroom.Classroom.ClassromName,
                        slot,
                        classroom.Priority,
                        cap.ClassCapacity,
                        cap.CustomerCount,
                        cap.LessonCapacity,
                        lesson.LessonName,
                        key,
                        null
                    ));
                    continue;
                }
            }
        }

        var unavailable = responses.Where(r => r.Reason != "MÜSAİT").ToList();
        if (unavailable.Count != 0)
            return unavailable;

        return responses;
    }

    public async Task<IEnumerable<FilterResponse>> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
    {
        var responses = new List<FilterResponse>();

        var start = resource.StartDate;
        var end = resource.FinishDate;

        var startTime = start.TimeOfDay;
        var finishTime = end.TimeOfDay;

        var lesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == resource.LessonId, cancellationToken);
        var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == resource.PackageId, cancellationToken);

        if (lesson == null || package == null)
            return responses;

        int duration = package.Duration ?? 0;
        long participantId = package.ParticipantId ?? 0;

        var slot = new TimeSlot
        {
            StartDate = start,
            EndDate = end,
            Duration = duration
        };

        var classrooms = await _context.PackageClassrooms
            .Include(x => x.Classroom)
            .AsNoTracking()
            .Where(x => 
            x.LessonId == resource.LessonId && 
            x.CompanyId == resource.CompanyId)
            .OrderBy(x => x.Priority)
            .ToListAsync(cancellationToken);

        foreach (var classroom in classrooms)
        {
            var classroomId = classroom.ClassroomId;
            var classroomName = classroom.Classroom.ClassromName;

            var educatorOk = await educatorService.IsEducatorAvailable(
                resource.EducatorId,
                (int)start.DayOfWeek,
                startTime,
                finishTime, cancellationToken
            );

            if (!educatorOk)
            {
                responses.Add(responseFactory.BuildEducatorMismatchResponse(
                    classroomId,
                    classroomName,
                    slot,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }

            var conflict = await conflictService.DetectConflict(
                classroomId,
                resource.LessonId,
                start,
                end,
                duration, cancellationToken
            );

            if (conflict.HasConflict && !conflict.IsSameLesson)
            {
                responses.Add(responseFactory.BuildDifferentLessonResponse(
                    classroomId,
                    classroomName,
                    slot,
                    conflict.ConflictingLesson ?? lesson.LessonName,
                    classroom.Classroom.Quta,
                    classroom.MaxCapacity,
                    0,
                    resource.UnicKey
                ));
                continue;
            }

            var cap = await capacityService.CheckCapacity(
                classroomId,
                resource.LessonId,
                start,
                end,
                duration,
                null,
                participantId, cancellationToken
            );

            if (cap.IsClosedGroup)
            {
                responses.Add(responseFactory.BuildClosedGroupResponse(
                    classroomId,
                    classroomName,
                    slot,
                    cap.ClassCapacity,
                    cap.CustomerCount,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }

            if (cap.IsBelowMinimum)
            {
                responses.Add(responseFactory.BuildMinimumConMismatchResponse(
                    classroom.ClassroomId,
                    classroom.Classroom.ClassromName,
                    slot,
                    cap.ClassCapacity,
                    cap.CustomerCount,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }

            if (cap.IsClassFull)
            {
                responses.Add(responseFactory.BuildClassFullResponse(
                    classroomId,
                    classroomName,
                    slot,
                    cap.ClassCapacity,
                    cap.CustomerCount,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }

            if (cap.IsLessonFull)
            {
                responses.Add(responseFactory.BuildLessonFullResponse(
                    classroomId,
                    classroomName,
                    slot,
                    cap.LessonCapacity,
                    cap.CustomerCount,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }

            if (cap.IsDifferentLesson)
            {
                responses.Add(responseFactory.BuildDifferentLessonResponse(
                    classroomId,
                    classroomName,
                    slot,
                    cap.LessonName ?? lesson.LessonName,
                    cap.ClassCapacity,
                    cap.LessonCapacity,
                    cap.CustomerCount,
                    resource.UnicKey
                ));
                continue;
            }

            if (cap.IsAvailable)
            {
                responses.Add(responseFactory.BuildAvailableResponse(
                    classroomId,
                    classroomName,
                    slot,
                    classroom.Priority,
                    cap.ClassCapacity,
                    cap.CustomerCount,
                    cap.LessonCapacity,
                    lesson.LessonName,
                    resource.UnicKey
                ));
                continue;
            }
        }

        return responses;
    }

    public async Task<ActualCustomerLesson> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.ActualCustomerLessons.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<ActualCustomerLesson> Update(ActualCustomerLesson resource, CancellationToken cancellationToken)
    {
        _context.ActualCustomerLessons.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<ActualCustomerLesson> SetApproveLesson(long id, CancellationToken cancellationToken)
    {
        var lesson = await _context.ActualCustomerLessons
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (lesson != null)
        {
            lesson.IsDone = true;
            _context.ActualCustomerLessons.Update(lesson);
            await _unitOfWork.ComplateAsync(cancellationToken);

            if (!lesson.CustomerLessonDetailId.HasValue) return lesson;

            var contractLesson = await _context.CustomerLessons
                .FirstOrDefaultAsync(i => i.Id == lesson.CustomerLessonDetailId.Value, cancellationToken) 
                ?? throw new ArgumentException("Customer lesson not found");

            contractLesson.IsDone = true;
            _context.CustomerLessons.Update(contractLesson);
            await _unitOfWork.ComplateAsync(cancellationToken);

            return lesson;
        }
        else
        {
            return new ActualCustomerLesson();
        }
    }

    public async Task<SetEducatorPaymentResource> SetPaymentEducator(SetEducatorPaymentResource resource, CancellationToken cancellationToken)
    {
        if (resource == null) throw new ArgumentNullException(nameof(resource));

        var startDate = DateTime.UtcNow.Date;
        var finishDate = startDate.AddDays(1).AddTicks(-1); // gün sonu UTC

        var actualList = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(i => i.StartDate >= startDate && i.CompanyId == resource.CompanyId)
            .ToListAsync(cancellationToken);

        var list = actualList
            .Where(i => i.FinishDate <= finishDate && i.CompanyId == resource.CompanyId)
            .ToList();

        var tempList = list
            .Where(i => i.LessonId == resource.LessonId
                      && i.EducatorId == resource.EducatorId
                      && i.IsPayedToEducator == false
                      && i.CompanyId == resource.CompanyId)
            .ToList();

        if (tempList.Count == 0)
            return resource;

        foreach (var item in tempList)
        {
            item.IsPayedToEducator = true;
            _context.ActualCustomerLessons.Update(item);
        }

        await _unitOfWork.ComplateAsync(cancellationToken);

        return resource;
    }

    public async Task<ActualCustomerLesson> CancelLesson(long id, CancellationToken cancellationToken)
    {
        var lesson = await _context.ActualCustomerLessons
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken)
            ?? throw new ArgumentException("Actual customer lesson not found");

        lesson.IsCancel = true;
        _context.ActualCustomerLessons.Update(lesson);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return lesson;
    }

    public async Task<Paginate<ActualCustomerLessonMainModel>> GetLessonMains(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var basePaged = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .Include(x => x.Lesson)
            .Select(x => new
            {
                Lesson = x,
                x.Id,
                x.Customer,
                x.Staff,
                x.StartDate,
                x.FinishDate,
                x.IsDone,
                x.CreatedBy,
                x.CreatedAt,
                x.UnicStrId,
                x.LessonId,
                x.IsMoved,
                x.IsPayedToEducator,
                x.IsCancel
            })
            .OrderByDescending(x => x.StartDate)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (basePaged.Items.Count == 0)
        {
            return new Paginate<ActualCustomerLessonMainModel>
            {
                Size = basePaged?.Size ?? pageRequest.PageSize,
                Index = basePaged?.Index ?? pageRequest.PageIndex,
                Count = basePaged?.Count ?? 0,
                Pages = basePaged?.Pages ?? 0,
                Items = Array.Empty<ActualCustomerLessonMainModel>()
            };
        }

        var lessonIds = basePaged.Items.Select(x => x.Lesson.LessonId).Distinct().ToList();
        var artPackageIds = basePaged.Items.Select(x => x.Lesson.LessonPackageId).Distinct().ToList();
        var classroomIds = basePaged.Items.Select(x => x.Lesson.ClassroomId).Distinct().ToList();

        var packages = await _context.ArtPackages
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.SubCategory)
            .Where(x => artPackageIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var classrooms = await _context.Classrooms
            .AsNoTracking()
            .Where(x => classroomIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.SubCategory)
            .Where(x => lessonIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var mappedItems = basePaged.Items.Select(x =>
        {
            return x.Lesson.FromActualCustomerLesson(packages, classrooms, lessons);
        }).ToList();

        var result = new Paginate<ActualCustomerLessonMainModel>
        {
            Size = basePaged.Size,
            Index = basePaged.Index,
            Count = basePaged.Count,
            Pages = basePaged.Pages,
            Items = mappedItems
        };

        return result;
    }

    public async Task<int> GetStudentCountInToDay(long companyId, CancellationToken cancellationToken)
    {
        var firstDate = DateTime.UtcNow.Date;
        var lastDate = firstDate.AddDays(1).AddTicks(-1);

        var customerCount = await _context.ActualCustomerLessons
           .AsNoTracking()
           .Where(i => i.CompanyId == companyId 
               && i.StartDate >= firstDate 
               && i.StartDate <= lastDate)
           .GroupBy(i => i.CustomerId)
           .CountAsync(cancellationToken);

        return customerCount;
    }

    //TODO: bitmeye yakin 3 gun ile sabitlenmis, dinamik olmali
    public async Task<int> DaysBeforeEnd(long companyId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await _context.CustomerPackageBasicInfos
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && now >= i.FinishDate.AddDays(-3) && now <= i.FinishDate)
            .CountAsync(cancellationToken);
    }

    public async Task<Paginate<PackageCountDto>> SaledPackages(long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var result = await (
            from ap in _context.ArtPackages
            join sc in _context.SubCategories on ap.SubCategoryId equals sc.Id
            join l in _context.Lessons on new { scId = sc.Id, lessonId = ap.LessonId } equals new { scId = l.SubCategoryId, lessonId = l.Id }
            join p in _context.Participants on ap.ParticipantId equals p.Id
            join cl in _context.CustomerLessons on ap.Id equals cl.LessonPackageId
            where cl.CompanyId == companyId
            group new { ap, sc, l, p, cl } by new
            {
                ap.LessonPackageName,
                sc.Id,
                sc.SubCategoryName,
                ap.SeanceCount,
                p.ParticipantName,
                l.LessonName,
                cl.LessonPackageId,
                cl.CompanyId
            } into g
            select new PackageCountDto
            {
                ArtPackageName = g.Key.LessonPackageName,
                SubCategoryCount = g.Select(x => x.sc.Id).Distinct().Count(),
                SubCategoryName = g.Key.SubCategoryName,
                PackageCount = g.Count(),
                SeanceCount = g.Key.SeanceCount,
                ParticipantName = g.Key.ParticipantName,
                LessonName = g.Key.LessonName,
                CompanyId = g.Key.CompanyId
            }
        )
        .AsNoTracking()
        .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        return result;
    }

    public async Task<Paginate<ActualCustomerLessonMainModel>> GetCurrentLessonSummary(DateTime startDate, DateTime finishDate,
        long companyId, PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var baseData = await _context.ActualCustomerLessons
           .AsNoTracking()
           .Where(i => i.CompanyId == companyId)
           .Where(i => i.StartDate >= startDate)
           .Where(i => i.StartDate <= finishDate)
           .Include(x => x.Customer)
           .Include(x => x.Staff)
           .Include(x => x.Lesson)
           .Select(x => new
           {
               Lesson = x,
               x.Id,
               x.Customer,
               x.Staff,
               x.StartDate,
               x.FinishDate,
               x.IsDone,
               x.CreatedBy,
               x.CreatedAt,
               x.UnicStrId,
               x.LessonId,
               x.IsMoved,
               x.IsPayedToEducator,
               x.IsCancel
           })
           .OrderByDescending(x => x.StartDate)
           .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (baseData.Items.Count == 0)
        {
            return new Paginate<ActualCustomerLessonMainModel>
            {
                Size = baseData?.Size ?? pageRequest.PageSize,
                Index = baseData?.Index ?? pageRequest.PageIndex,
                Count = baseData?.Count ?? 0,
                Pages = baseData?.Pages ?? 0,
                Items = Array.Empty<ActualCustomerLessonMainModel>()
            };
        }

        var lessonIds = baseData.Items.Select(x => x.Lesson.LessonId).Distinct().ToList();
        var artPackageIds = baseData.Items.Select(x => x.Lesson.LessonPackageId).Distinct().ToList();
        var classroomIds = baseData.Items.Select(x => x.Lesson.ClassroomId).Distinct().ToList();

        var packages = await _context.ArtPackages
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.SubCategory)
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var classrooms = await _context.Classrooms
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.SubCategory)
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var mappedItems = baseData.Items.Select(x =>
        {
            return x.Lesson.FromActualCustomerLesson(packages, classrooms, lessons);
        }).ToList();

        var result = new Paginate<ActualCustomerLessonMainModel>
        {
            Size = baseData.Size,
            Index = baseData.Index,
            Count = baseData.Count,
            Pages = baseData.Pages,
            Items = mappedItems
        };

        return result;
    }

    public async Task<Paginate<ActuelCustomerLessonResource>> GetActiveLessons(long companyId, PageRequest pageRequest, CancellationToken cancellationToken) // aktif dersleri getirir
    {
        var lessons = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.FinishDate > DateTime.UtcNow)
            .Include(x => x.Customer)
            .Include(x => x.LessonPackage)
            .Include(x => x.Classroom)
            .Include(x => x.Lesson)
            .Select(x => new ActuelCustomerLessonResource
            {
                LessonName = x.Lesson.LessonName,
                CustomerId = x.CustomerId,
                Classroom = x.Classroom.ClassromName,
                CustomerName = x.Customer.Name + " " + x.Customer.Surname,
                StartAt = x.StartDate,
                FinishAt = x.FinishDate,
                PackageName = x.LessonPackage.LessonPackageName
            })
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        return lessons;
    }

    public async Task<IEnumerable<MainLessonAndDates>> LessonsInWeek(long companyId, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
        var thisWeekEnd = thisWeekStart.AddDays(7).AddTicks(-1);

        var list = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Include(i => i.Classroom)
            .Include(i => i.LessonPackage)
            .Include(i => i.Lesson)
            .Where(i => i.CompanyId == companyId 
            && i.StartDate >= thisWeekStart 
            && i.StartDate <= thisWeekEnd)
            .ToListAsync(cancellationToken);

        var grouped = from l in list
                      group l by new
                      {
                          l.ClassroomId,
                          l.Classroom.ClassromName,
                          l.LessonPackageId,
                          l.LessonPackage.LessonPackageName,
                          l.LessonId,
                          l.Lesson.LessonName,
                          l.StartDate,
                          l.FinishDate
                      } into res
                      select new
                      {
                          res.Key.ClassroomId,
                          ClassroomName = res.Key.ClassromName,
                          res.Key.LessonPackageId,
                          LessonPackageName = res.Key.LessonPackageName,
                          res.Key.LessonId,
                          res.Key.LessonName,
                          res.Key.StartDate,
                          EndDate = res.Key.FinishDate
                      };

        return [.. (from item in grouped.ToList()
                let dates = new List<DateTime> { item.StartDate, item.EndDate }
                let lessonsAndDate = new LessonAndDates() { Name = item.LessonPackageName, LessonDates = dates }
                select new MainLessonAndDates()
                { LessonAndDates = lessonsAndDate, Name = item.LessonName })];
    }
}

using Adoroid.Core.Application.Requests;
using Adoroid.Core.Repository.Paging;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.ActualCustomerLessonRepositories;
using Timemula.Application.Repositories.CustomerLessonRepositories;
using Timemula.Application.Security;
using Timemula.Domain;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Consts;
using Timemula.Domain.Entities;
using Timemula.Domain.Enums;

namespace Timemula.Persistence.Repositories.CustomerLessonRepositories;

public class CustomerLessonRepository(
    TimemulaDbContext context,
    IUnitOfWork unitOfWork,
    IActualCustomerLessonRepository actualCustomerLessonRepository)
    : BaseRepository(context, unitOfWork), ICustomerLessonRepository
{
    private readonly IActualCustomerLessonRepository _repo = actualCustomerLessonRepository;

    public async Task<CustomerLesson> Add(CustomerLesson resource, CancellationToken cancellationToken)
    {
        await _context.CustomerLessons.AddAsync(resource, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<Paginate<CustomerLesson>> TempToActual(PageRequest pageRequest, string unicKey, long customerId, CancellationToken cancellationToken)
    {
        var tempLessons = await _context.CustomerLessonsTemps
            .AsNoTracking()
            .Where(i => i.UnicStrId == unicKey)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        if (tempLessons.Count == 0)
            return new Paginate<CustomerLesson>
            {
                Count = 0,
                Index = pageRequest.PageIndex,
                Items = [],
                Pages = pageRequest.PageSize,
                Size = 0
            };

        var lessons = tempLessons.Items.Select(item => new CustomerLesson
        {
            LessonPackageId = item.LessonPackageId,
            ClassroomId = item.ClassroomId,
            CreatedAt = item.CreatedAt,
            CreatedBy = item.CreatedBy,
            CustomerId = customerId,
            EducatorId = item.EducatorId,
            FinishDate = item.FinishDate,
            IsDone = item.IsDone,
            IsPayedToEducator = item.IsPayedToEducator,
            LessonId = item.LessonId,
            UnicStrId = item.UnicStrId,
            StartDate = item.StartDate,
            CompanyId = item.CompanyId
        }).ToList();

        await AddRange(lessons, cancellationToken);

        var tempBasic = await _context.CustomerPackageBasicInfoTemps
            .FirstOrDefaultAsync(i => i.UnicKey == unicKey, cancellationToken);

        if (tempBasic != null)
            _context.CustomerPackageBasicInfoTemps.Remove(tempBasic);

        var tempAcc = await _context.AccountingTransactionTemps
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.UnicKey == unicKey, cancellationToken);

        if (tempAcc != null)
        {
            var lastBalance = await _context.AccountingTransactions
                .AsNoTracking()
                .Where(i => i.CustomerId == customerId &&
                            i.PersonType == (int)PersonTypeEnum.Customer)
                .OrderByDescending(i => i.Id)
                .Select(i => i.Balance)
                .FirstOrDefaultAsync(cancellationToken);

            var acc = new AccountingTransaction
            {
                CreatedAt = tempAcc.CreatedAt,
                CreatedBy = tempAcc.CreatedBy,
                CustomerId = customerId,
                PersonType = (int)PersonTypeEnum.Customer,
                Debt = tempAcc.Debt,
                Balance = lastBalance + tempAcc.Debt,
                Claim = 0,
                RelatingId = unicKey,
                AccountingTransactionTypeId = (int)TransactionTypeEnum.PaketSatis
            };

            await _context.AccountingTransactions.AddAsync(acc, cancellationToken);
            _context.AccountingTransactionTemps.Remove(tempAcc);
        }

        await _context.BulkDeleteAsync(tempLessons.Items, cancellationToken: cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new Paginate<CustomerLesson>
        {
            Count = tempLessons.Count,
            Index = tempLessons.Index,
            Items = lessons,
            Pages = tempLessons.Pages,
            Size = tempLessons.Size
        };
    }


    public async Task<IEnumerable<CustomerLesson>> AddRange(List<CustomerLesson> resource, CancellationToken cancellationToken)
    {
        await using var trx = await _context.Database.BeginTransactionAsync(cancellationToken);

        var first = resource[0];
        var createdBy = first.CreatedBy;

        var educatorClassroom = await _context.EducatorClassrooms
            .FirstOrDefaultAsync(i =>
                i.EducatorId == first.EducatorId &&
                i.ClassroomId == first.ClassroomId, cancellationToken);

        var basicInfo = new CustomerPackageBasicInfo()
        {
            LessonPackageId = first.LessonPackageId,
            ClassroomId = first.ClassroomId,
            CreatedAt = first.CreatedAt,
            CreatedBy = createdBy,
            CustomerId = first.CustomerId,
            StaffId = first.EducatorId,
            StartDate = resource.Min(i => i.StartDate),
            FinishDate = resource.Max(i => i.FinishDate)
        };

        await _context.CustomerPackageBasicInfos.AddAsync(basicInfo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var customerDays = await _context.CustomerDays
            .FirstOrDefaultAsync(i => i.UniqKey == first.UnicStrId, cancellationToken);

        if (customerDays != null)
        {
            customerDays.BasicInfoId = basicInfo.Id;
            customerDays.CustomerId = basicInfo.CustomerId;
            _context.CustomerDays.Update(customerDays);
        }

        if (educatorClassroom != null &&
            educatorClassroom.CurrentPersonCount < educatorClassroom.ClassroomCapacity)
        {
            educatorClassroom.CurrentPersonCount += 1;
            _context.EducatorClassrooms.Update(educatorClassroom);
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _context.CustomerLessons.AddRangeAsync(resource, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var actualList = resource.Select(item => new ActualCustomerLesson
        {
            LessonPackageId = item.LessonPackageId,
            ClassroomId = item.ClassroomId,
            CustomerId = item.CustomerId,
            CustomerLessonDetailId = item.Id,
            EducatorId = item.EducatorId,
            FinishDate = item.FinishDate,
            IsDone = item.IsDone,
            LessonId = item.LessonId,
            StartDate = item.StartDate,
            UnicStrId = item.UnicStrId
        }).ToList();

        await _context.AddRangeAsync(actualList, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await trx.CommitAsync(cancellationToken);

        return resource;
    }

    public async Task<CustomerLesson> GetDetail(long id, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessons.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Paginate<CustomerLesson>> List(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessons
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<CustomerLesson>> ListByPackage(PageRequest pageRequest, long customerId, string unicStrId, CancellationToken cancellationToken)
    {
        return await _context.CustomerLessons
            .Include(i => i.Lesson)
            .Include(i => i.LessonPackage)
            .Include(i => i.Customer)
            .Include(i => i.Classroom)
            .Include(i => i.Staff)
            .AsNoTracking()
            .Where(i => i.CustomerId == customerId && i.UnicStrId == unicStrId)
            .OrderBy(i => i.StartDate)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<CustomerLessonModel>> ListByCustomer(PageRequest pageRequest, long customerId, CancellationToken cancellationToken)
    {
        var query = from cl in _context.CustomerLessons
                    join l in _context.Lessons on cl.LessonId equals l.Id
                    join ap in _context.ArtPackages on cl.LessonPackageId equals ap.Id
                    join c in _context.Classrooms on cl.ClassroomId equals c.Id
                    group cl by new
                    {
                        cl.CustomerId,
                        cl.LessonPackageId,
                        l.LessonName,
                        cl.LessonId,
                        ap.LessonPackageName,
                        c.ClassromName,
                        cl.ClassroomId,
                        cl.UnicStrId,
                        cl.CreatedBy
                    } into g
                    select new CustomerLessonModel
                    {
                        CustomerId = g.Key.CustomerId,
                        LessonPackageId = g.Key.LessonPackageId,
                        LessonName = g.Key.LessonName,
                        LessonId = g.Key.LessonId,
                        LessonPackageName = g.Key.LessonPackageName,
                        ClassromName = g.Key.ClassromName,
                        ClassroomId = g.Key.ClassroomId,
                        MinStartDate = g.Min(x => x.StartDate),
                        MaxFinishDate = g.Max(x => x.FinishDate),
                        UnicStrId = g.Key.UnicStrId,
                        CreatedBy = g.Key.CreatedBy
                    };

        return await query.Where(i => i.CustomerId == customerId).ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);
    }

    public async Task<Paginate<CustomerLessonsTempMainDto>> ListByCustomerTemp(PageRequest pageRequest, long companyId, CancellationToken cancellationToken)
    {
        var result = await _context.CustomerLessonsTemps
            .Include(i => i.LessonPackage)
            .Include(i => i.Lesson)
            .Include(i => i.Classroom)
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToPaginateAsync(pageRequest.PageIndex, pageRequest.PageSize, cancellationToken);

        var items = result.Items.GroupBy(i => new
        {
            i.LessonPackageId,
            i.LessonId,
            i.LessonPackage.LessonPackageName,
            i.LessonPackage.SeanceCount,
            i.Lesson.LessonName,
            i.ClassroomId,
            i.Classroom.ClassromName,
            i.UnicStrId,
            i.CreatedBy
        }).Select(g => new CustomerLessonsTempMainDto
            {
                LessonPackageId = g.Key.LessonPackageId,
                LessonPackageName = g.Key.LessonPackageName,
                SeanceCount = g.Key.SeanceCount,
                LessonId = g.Key.LessonId,
                LessonName = g.Key.LessonName,
                ClassroomId = g.Key.ClassroomId,
                ClassromName = g.Key.ClassromName,
                UnicStrId = g.Key.UnicStrId,
                CreatedBy = g.Key.CreatedBy,
                MinStartDate = g.Min(x => x.StartDate),
                MaxFinishDate = g.Max(x => x.FinishDate)
            })
            .OrderByDescending(i => i.MinStartDate)
            .ToList();

        return new Paginate<CustomerLessonsTempMainDto>
        {
            Count = result.Count,
            Items = items,
            Index = result.Index,
            Pages = result.Pages,
            Size = result.Size
        };
    }

    public async Task<IEnumerable<FilterResponse>> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
    {
        var unicKey = Encryptor.RandomString(20);
        var filterResponses = new List<FilterResponse>();
        resource.StartDate = resource.StartDate;
        resource.FinishDate = resource.FinishDate;

        var currentLesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == resource.LessonId, cancellationToken);

        var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == resource.PackageId, cancellationToken);

        if (package == null) return [];

        var seanceCount = package.SeanceCount;
        var duration = package.Duration ?? 0;
        var participantId = package.ParticipantId ?? 0;

        var classrooms = await _context.PackageClassrooms
            .Include(i => i.Classroom)
            .Include(i => i.Lesson)
            .AsNoTracking()
            .Where(i => i.LessonId == resource.LessonId)
            .ToListAsync(cancellationToken: cancellationToken);


        var tomorrow = resource.StartDate;
        var dates = new List<DateTime>();

        while (true)
        {
            var day = (int)tomorrow.DayOfWeek;
            if (resource.Days != null)
            {
                var dayList = resource.Days
                    .Where(i => i.DayIndex == day)
                    .ToList();

                if (dayList.Count > 0)
                {
                    if (dates.Count < seanceCount)
                    {
                        dates.Add(tomorrow);
                        tomorrow = tomorrow.AddDays(1);
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    tomorrow = tomorrow.AddDays(1);
                }
            }
        }

        var isFinishClassroom = false;
        foreach (var itemClassroom in classrooms.OrderBy(i => i.Priority))
        {
            if (isFinishClassroom)
            {
                break;
            }
            var successResult = true;
            var classroomId = itemClassroom.ClassroomId;
            var classroomMaxCapacity = itemClassroom.Classroom.Quta;
            var lessonMaxCapacity = itemClassroom.MaxCapacity;
            var lessonMinCapacity = itemClassroom.MinCapacity;
            var classroomPriority = itemClassroom.Priority;

            foreach (var item in dates)
            {
                var currentLastDate = new DateTime(item.Year, item.Month, item.Day, item.Hour, item.Minute, 0);
                if (!successResult)
                {
                    break;
                }
                var list = await _context.CustomerLessons
                    .Include(i => i.Lesson)
            .Include(i => i.LessonPackage)
            .Include(i => i.Customer)
            .Include(i => i.Classroom)
            .Include(i => i.Staff)
                    .Where(i => i.CompanyId == resource.CompanyId)
                    .Where(i => (i.StartDate <= item && i.FinishDate >= currentLastDate) || (i.StartDate <= item.AddMinutes(duration)
                        && i.FinishDate >= currentLastDate.AddMinutes(duration)))
                    .Where(i => i.ClassroomId == classroomId && i.LessonId == resource.LessonId)
                    .ToListAsync(cancellationToken: cancellationToken);

                if (list.Count > 0)
                {
                    var customerCountQuery = from customer in list
                                             group customer by customer.CustomerId into x
                                             select new
                                             {
                                                 groupedCutomer = x.Key,
                                                 groupedCount = x.Count()
                                             };

                    var customerCount = customerCountQuery.Count(); // count of customer in classroom

                    if (classroomMaxCapacity > customerCount) // classroom capacity ve count of customer
                    {
                        foreach (var itemList in list)
                        {
                            if (participantId == (int)ParticipantEnum.KapaliGrub)
                            {
                                var response = new FilterResponse()
                                {
                                    ClassroomId = classroomId,
                                    ClassroomName = itemClassroom.Classroom.ClassromName,
                                    LessonStart = item,
                                    LessonFinish = currentLastDate.AddMinutes(duration),
                                    Priority = 0,
                                    ClassroomCapacity = itemClassroom.Classroom.Quta,
                                    CustomerCount = customerCount,
                                    IsClosed = true,
                                    LessonCapacity = itemClassroom.MaxCapacity,
                                    Description = $"{itemClassroom.Classroom.ClassromName} - {item} - " +
                                    $"{currentLastDate.AddMinutes(duration)} {currentLesson.LessonName.Trim()}  " +
                                    $"Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta} (KAPALI GRUB VAR)",
                                    LessonName = currentLesson.LessonName,
                                    Reason = "KAPALI GRUB VAR",
                                    UnicKey = unicKey
                                };
                                filterResponses.Add(response);
                                successResult = false;
                                break;
                            }
                            else
                            {
                                if (lessonMaxCapacity > customerCount && customerCount >= lessonMinCapacity) // is available classroom capacity? 
                                {
                                    if (filterResponses.Count < seanceCount)
                                    {
                                        if (resource.PackageId == itemList.LessonPackageId)
                                        {
                                            var response = new FilterResponse()
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = itemClassroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = itemClassroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = false,
                                                LessonCapacity = itemClassroom.MaxCapacity,
                                                Description = $"{itemClassroom.Classroom.ClassromName} - {item} - " +
                                                $"{currentLastDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} " +
                                                $"({classroomPriority}. Öncelikli) Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta} " +
                                                $"Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (MÜSAİT)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "MÜSAİT",
                                                UnicKey = unicKey
                                            };
                                            filterResponses.Add(response);
                                            break;
                                        }
                                        else
                                        {
                                            var response = new FilterResponse()
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = itemClassroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = itemClassroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = true,
                                                LessonCapacity = itemClassroom.MaxCapacity,
                                                Description = $"{itemClassroom.Classroom.ClassromName} - {item} - " +
                                                $"{currentLastDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} " +
                                                $"({classroomPriority}. Öncelikli) Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta}" +
                                                $" Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (SINIF MÜsAİT FAKAT FARKLI BİR DERS İŞLENİYOR)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR",
                                                UnicKey = unicKey
                                            };
                                            filterResponses.Add(response);
                                            successResult = false;
                                            break;
                                        }
                                    }
                                    else if (filterResponses.Count == seanceCount)
                                    {
                                        isFinishClassroom = true;
                                        break;
                                    }
                                    else
                                    {
                                        filterResponses = new List<FilterResponse>();
                                        successResult = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    var response = new FilterResponse()
                                    {
                                        ClassroomId = classroomId,
                                        ClassroomName = itemClassroom.Classroom.ClassromName,
                                        LessonStart = itemList.StartDate,
                                        LessonFinish = itemList.FinishDate,
                                        Priority = classroomPriority,
                                        ClassroomCapacity = itemClassroom.Classroom.Quta,
                                        CustomerCount = customerCount,
                                        IsClosed = true,
                                        LessonCapacity = itemClassroom.MaxCapacity,
                                        Description = $"{itemClassroom.Classroom.ClassromName} - {item} - {currentLastDate.AddMinutes(duration)}" +
                                        $" {itemList.Lesson.LessonName.Trim()} ({classroomPriority}. Öncelikli) " +
                                        $"Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta} Ders Kontenjan: " +
                                        $"{customerCount}/{lessonMaxCapacity} (DERS KONTENJANI DOLMUŞ)",
                                        LessonName = currentLesson.LessonName,
                                        Reason = "DERS KONTENJANI DOLMUŞ",
                                        UnicKey = unicKey
                                    };
                                    filterResponses.Add(response);
                                    successResult = false;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        var response = new FilterResponse()
                        {
                            ClassroomId = classroomId,
                            ClassroomName = itemClassroom.Classroom.ClassromName,
                            LessonStart = item,
                            LessonFinish = currentLastDate.AddMinutes(duration),
                            Priority = 0,
                            ClassroomCapacity = itemClassroom.Classroom.Quta,
                            CustomerCount = customerCount,
                            IsClosed = true,
                            LessonCapacity = itemClassroom.MaxCapacity,
                            Description = $"{itemClassroom.Classroom.ClassromName} - {item} - {currentLastDate.AddMinutes(duration)}" +
                            $" {currentLesson.LessonName.Trim()}  Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta}" +
                            $" (SINIF KONTENJANI DOLMUŞ)",
                            LessonName = currentLesson.LessonName,
                            Reason = "SINIF KONTENJANI DOLMUŞ",
                            UnicKey = unicKey
                        };
                        filterResponses.Add(response);
                        successResult = false;
                        break;
                    }
                }
                else
                {
                    var response = new FilterResponse()
                    {
                        ClassroomId = classroomId,
                        ClassroomName = itemClassroom.Classroom.ClassromName,
                        LessonStart = item,
                        LessonFinish = currentLastDate.AddMinutes(duration),
                        Priority = itemClassroom.Priority,
                        ClassroomCapacity = itemClassroom.Classroom.Quta,
                        CustomerCount = 0,
                        IsClosed = false,
                        LessonCapacity = itemClassroom.MaxCapacity,
                        Description = $"{itemClassroom.Classroom.ClassromName} - {item} - {currentLastDate.AddMinutes(duration)} " +
                        $"{currentLesson.LessonName.Trim()} ({itemClassroom.Priority}. " +
                        $"Öncelikli) Sınıf Kontenjan: 0/{itemClassroom.Classroom.Quta} (MÜSAİT)",
                        LessonName = currentLesson.LessonName,
                        Reason = "MÜSAİT",
                        UnicKey = unicKey
                    };
                    filterResponses.Add(response);
                }
            }
        }
        return filterResponses;
    }

    private class StartEnd
    {
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
    }
    public async Task<IEnumerable<FilterResponse>> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        var unicKey = Encryptor.RandomString(20);
        var filterResponses = new List<FilterResponse>();
        var startEnds = new List<StartEnd>();
        var resultDaysAndHours = new List<DayAndHours>();

        var currentLesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == resource.LessonId, cancellationToken);

        var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == resource.PackageId, cancellationToken);
        if (package == null) return filterResponses;

        var seanceCount = package.SeanceCount;
        var duration = package.Duration ?? 0;
        var participantId = package.ParticipantId ?? 0;

        var classrooms = await _context.PackageClassrooms
            .Include(i => i.Classroom)
            .Include(i => i.Lesson)
            .AsNoTracking()
            .Where(i => i.LessonId == resource.LessonId)
            .ToListAsync(cancellationToken);

        var tomorrow = resource.StartTime;
        //  List<DateTime> dates = new List<DateTime>();

        var status = true;
        #region tum_gunlerin_bulunmasi
        while (status)
        {
            var day = (int)tomorrow.DayOfWeek;
            var dayList = resource.DayAndHourList.Where(i => i.Day == day).ToList();
            if (dayList.Count > 0)
            {
                if (startEnds.Count < seanceCount)
                {
                    var startTime = TimeSpan.Parse(dayList[0].DayStartTime);
                    var finishTime = TimeSpan.Parse(dayList[0].DayFinishTime);

                    var startEnd = new StartEnd()
                    {
                        EndDate = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, finishTime.Hours, finishTime.Minutes, finishTime.Seconds),
                        StartDate = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, startTime.Hours, startTime.Minutes, startTime.Seconds)
                    };
                    startEnds.Add(startEnd);

                    var resultDays = resultDaysAndHours
                        .Where(i => i.Day == day)
                        .ToList();

                    if (resultDays.Count == 0)
                    {
                        var dayAndHours = new DayAndHours
                        {
                            Day = day,
                            DayFinishTime = dayList[0].DayFinishTime,
                            DayStartTime = dayList[0].DayStartTime
                        };
                        resultDaysAndHours.Add(dayAndHours);
                    }
                    tomorrow = tomorrow.AddDays(1);
                }
                else
                {
                    status = false;
                    break;
                }
            }
            else
            {
                try
                {
                    tomorrow = tomorrow.AddDays(1);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
        }
        #endregion
        var isFinishClassroom = false;
        var successResult = true;
        foreach (var itemClassroom in classrooms.OrderBy(i => i.Priority))
        {
            if (isFinishClassroom)
            {
                break;
            }
            successResult = true;
            var classroomId = itemClassroom.ClassroomId;
            var classroomMaxCapacity = itemClassroom.Classroom.Quta;
            var lessonMaxCapacity = itemClassroom.MaxCapacity;
            var lessonMinCapacity = itemClassroom.MinCapacity;
            var classroomPriority = itemClassroom.Priority;
            foreach (var item in startEnds)
            {
                foreach (var itemDayHours in resource.DayAndHourList)
                {
                    #region egitmen_kontrolu
                    var timeSpanStart = TimeSpan.Parse(itemDayHours.DayStartTime);
                    var timeSpanFinish = TimeSpan.Parse(itemDayHours.DayFinishTime);

                    var educatorWorkingHours = await _context.EducatorDaysHours
                        .AsNoTracking()
                        .Where(i =>
                            i.EducatorId == resource.EducatorId &&
                            i.Day == itemDayHours.Day &&
                            i.StartTime <= timeSpanStart &&
                            i.FinishTime >= timeSpanFinish)
                        .ToListAsync(cancellationToken);

                    if (educatorWorkingHours.Count != 0) continue;
                    {
                        var response = new FilterResponse()
                        {
                            ClassroomId = classroomId,
                            ClassroomName = itemClassroom.Classroom.ClassromName,
                            LessonStart = item.StartDate,
                            LessonFinish = item.EndDate.AddMinutes(duration),
                            Priority = 0,
                            ClassroomCapacity = itemClassroom.Classroom.Quta,
                            CustomerCount = 0,
                            IsClosed = true,
                            LessonCapacity = itemClassroom.MaxCapacity,
                            Description = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
                            LessonName = currentLesson.LessonName,
                            Reason = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
                            UnicKey = unicKey
                        };
                        foreach (var resultItem in filterResponses
                                     .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                     .ToList())
                        {
                            filterResponses.Remove(resultItem);
                        }
                        filterResponses.Add(response);
                        successResult = false;
                        break;
                    }
                    #endregion
                }
                if (!successResult)
                    break;

                var list = await _context.ActualCustomerLessons
                    .AsNoTracking()
                    .Include(i => i.Lesson)
                    .Where(i =>
                        (i.StartDate <= item.StartDate && i.FinishDate >= item.EndDate) || (i.StartDate <= item.StartDate && i.FinishDate >= item.StartDate.AddMinutes(duration)))
                    .Where(i => i.ClassroomId == classroomId && i.LessonId == resource.LessonId && i.CompanyId == resource.CompanyId)
                    .ToListAsync(cancellationToken);

                if (resource.CustomerId.HasValue && resource.CustomerId.Value != 0)
                    list = [.. list.Where(i => i.CustomerId != resource.CustomerId)];
                else
                    seanceCount += 1;

                if (list.Count > 0)
                {
                    var customerCountQuery = from customer in list
                                             group customer by customer.CustomerId into x
                                             select new
                                             {
                                                 groupedCutomer = x.Key,
                                                 groupedCount = x.Count()
                                             };

                    var customerCount = customerCountQuery.Count();

                    if (classroomMaxCapacity > customerCount)
                    {
                        foreach (var itemList in list)
                        {
                            if (participantId == (int)ParticipantEnum.KapaliGrub)
                            {
                                var response = new FilterResponse()
                                {
                                    ClassroomId = classroomId,
                                    ClassroomName = itemClassroom.Classroom.ClassromName,
                                    LessonStart = item.StartDate,
                                    LessonFinish = item.EndDate.AddMinutes(duration),
                                    Priority = 0,
                                    ClassroomCapacity = itemClassroom.Classroom.Quta,
                                    CustomerCount = customerCount,
                                    IsClosed = true,
                                    LessonCapacity = itemClassroom.MaxCapacity,
                                    Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)}" +
                                    $" {currentLesson.LessonName.Trim()}  Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta}" +
                                    $" (KAPALI GRUB VAR)",
                                    LessonName = currentLesson.LessonName,
                                    Reason = "KAPALI GRUB VAR",
                                    UnicKey = unicKey
                                };
                                foreach (var resultItem in filterResponses.Where(i => i.ClassroomId == classroomId && i.IsClosed == false).ToList())
                                {
                                    filterResponses.Remove(resultItem);
                                }
                                filterResponses.Add(response);
                                successResult = false;
                                break;
                            }
                            else
                            {
                                if (lessonMaxCapacity > customerCount && customerCount >= lessonMinCapacity)
                                {
                                    if (filterResponses.Count < seanceCount)
                                    {
                                        if (resource.PackageId == itemList.LessonPackageId)
                                        {

                                            var response = new FilterResponse
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = itemClassroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = itemClassroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = false,
                                                LessonCapacity = itemClassroom.MaxCapacity,
                                                Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - " +
                                                $"{item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} ({classroomPriority}." +
                                                $" Öncelikli) Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta}" +
                                                $" Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (MÜSAİT)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "MÜSAİT",
                                                UnicKey = unicKey,
                                                resultDaysAndHours = resultDaysAndHours
                                            };
                                            filterResponses.Add(response);
                                            break;
                                        }
                                        else
                                        {
                                            var response = new FilterResponse()
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = itemClassroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = itemClassroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = true,
                                                LessonCapacity = itemClassroom.MaxCapacity,
                                                Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - " +
                                                $"{item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} ({classroomPriority}." +
                                                $" Öncelikli) Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta} " +
                                                $"Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR",
                                                UnicKey = unicKey
                                            };
                                            foreach (var resultItem in filterResponses
                                                         .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                                         .ToList())
                                            {
                                                filterResponses.Remove(resultItem);
                                            }
                                            filterResponses.Add(response);
                                            successResult = false;
                                            break;
                                        }
                                    }
                                    else if (filterResponses.Count == seanceCount)
                                    {
                                        isFinishClassroom = true;
                                        break;
                                    }
                                    else
                                    {
                                        filterResponses = new List<FilterResponse>();
                                        successResult = false;
                                        break;
                                    }
                                }
                                else
                                {
                                    var response = new FilterResponse()
                                    {
                                        ClassroomId = classroomId,
                                        ClassroomName = itemClassroom.Classroom.ClassromName,
                                        LessonStart = itemList.StartDate,
                                        LessonFinish = itemList.FinishDate,
                                        Priority = classroomPriority,
                                        ClassroomCapacity = itemClassroom.Classroom.Quta,
                                        CustomerCount = customerCount,
                                        IsClosed = true,
                                        LessonCapacity = itemClassroom.MaxCapacity,
                                        Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - " +
                                        $"{item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} ({classroomPriority}. " +
                                        $"Öncelikli) Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta} Ders Kontenjan:" +
                                        $" {customerCount}/{lessonMaxCapacity} (DERS KONTENJANI DOLMUŞ)",
                                        LessonName = currentLesson.LessonName,
                                        Reason = "DERS KONTENJANI DOLMUŞ",
                                        UnicKey = unicKey
                                    };
                                    foreach (var resultItem in filterResponses
                                                 .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                                 .ToList())
                                    {
                                        filterResponses.Remove(resultItem);
                                    }
                                    filterResponses.Add(response);
                                    successResult = false;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        var response = new FilterResponse()
                        {
                            ClassroomId = classroomId,
                            ClassroomName = itemClassroom.Classroom.ClassromName,
                            LessonStart = item.StartDate,
                            LessonFinish = item.EndDate.AddMinutes(duration),
                            Priority = 0,
                            ClassroomCapacity = itemClassroom.Classroom.Quta,
                            CustomerCount = customerCount,
                            IsClosed = true,
                            LessonCapacity = itemClassroom.MaxCapacity,
                            Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)}" +
                            $" {currentLesson.LessonName.Trim()}  Sınıf Kontenjan:{customerCount}/{itemClassroom.Classroom.Quta}" +
                            $" (SINIF KONTENJANI DOLMUŞ)",
                            LessonName = currentLesson.LessonName,
                            Reason = "SINIF KONTENJANI DOLMUŞ",
                            UnicKey = unicKey
                        };
                        foreach (var resultItem in filterResponses
                                     .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                     .ToList())
                        {
                            filterResponses.Remove(resultItem);
                        }
                        filterResponses.Add(response);
                        successResult = false;
                        break;
                    }
                }
                else
                {
                    var response = new FilterResponse
                    {
                        ClassroomId = classroomId,
                        ClassroomName = itemClassroom.Classroom.ClassromName,
                        LessonStart = item.StartDate,
                        LessonFinish = item.EndDate.AddMinutes(duration),
                        Priority = itemClassroom.Priority,
                        ClassroomCapacity = itemClassroom.Classroom.Quta,
                        CustomerCount = 0,
                        IsClosed = false,
                        LessonCapacity = itemClassroom.MaxCapacity,
                        Description = $"{itemClassroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)}" +
                        $" {currentLesson.LessonName.Trim()} ({itemClassroom.Priority}. Öncelikli) Sınıf Kontenjan: 0/{itemClassroom.Classroom.Quta}" +
                        $" (MÜSAİT)",
                        LessonName = currentLesson.LessonName,
                        Reason = "MÜSAİT",
                        UnicKey = unicKey,
                        resultDaysAndHours = resultDaysAndHours
                    };
                    filterResponses.Add(response);
                }
            }
        }

        return filterResponses;
    }

    public async Task<CustomerLesson> Remove(long id, CancellationToken cancellationToken)
    {
        var resource = await GetDetail(id, cancellationToken);
        _context.CustomerLessons.Remove(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CustomerLesson> Update(CustomerLesson resource, CancellationToken cancellationToken)
    {
        _context.CustomerLessons.Update(resource);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<IEnumerable<string>> ListCustomerDayNames(long basicInfoId, CancellationToken cancellationToken)
    {
        var days = new List<string>();
        var customerDays = await _context.CustomerDays
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.BasicInfoId == basicInfoId, cancellationToken);

        if (customerDays == null) return days;

        var daysStr = customerDays.DaysArray;
        if (daysStr != null)
        {
            var dayArr = daysStr.Split(',');
            foreach (var item in dayArr)
            {
                var dayNumber = int.Parse(item);
                switch (dayNumber)
                {
                    case 1:
                        days.Add(Constants.Monday);
                        break;
                    case 2:
                        days.Add(Constants.Tuesday);
                        break;
                    case 3:
                        days.Add(Constants.Wednesday);
                        break;
                    case 4:
                        days.Add(Constants.Thursday);
                        break;
                    case 5:
                        days.Add(Constants.Friday);
                        break;
                    case 6:
                        days.Add(Constants.Saturday);
                        break;
                    default:
                        days.Add(Constants.Sunday);
                        break;
                }
            }
        }

        return days;
    }

    public async Task<IEnumerable<string>> GetCustomerDayDetail(string unicKey, CancellationToken cancellationToken)
    {
        var model = await _context.CustomerDays
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.UniqKey == unicKey, cancellationToken);
        string[] list = [];

        if (model?.DaysArray != null)
        {
            list = model?.DaysArray.Split(',');
        }

        return list;
    }

    public async Task<IEnumerable<FilterResponse>> ApproveChange(ChangePackageResource resource, CancellationToken cancellationToken)
    {
        var customerLessons = new List<ActualCustomerLesson>();
        var lessonList = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(i => i.UnicStrId == resource.UnicKey && i.CustomerId == resource.CustomerId)
            .ToListAsync(cancellationToken);

        var lesson = await _context.ActualCustomerLessons
            .FirstOrDefaultAsync(i => i.CustomerLessonDetailId == resource.CurrentLessonId, cancellationToken);

        if (lesson is not null)
        {
            var index = lessonList.IndexOf(lesson);
            customerLessons = [.. lessonList.Skip(index)];
        }

        var filterResponses = new List<FilterResponse>();
        var startEnds = new List<StartEnd>();
        var resultDaysAndHours = new List<DayAndHours>();

        if (lesson is null) return filterResponses;
        {
            var currentLesson = await _context.Lessons.FirstOrDefaultAsync(i => i.Id == lesson.LessonId, cancellationToken);

            var package = await _context.ArtPackages.FirstOrDefaultAsync(i => i.Id == lesson.LessonPackageId, cancellationToken);
            var lessonsCount = customerLessons.Count;
            if (package is null) return filterResponses;

            var duration = package.Duration ?? 0;
            var participantId = package.ParticipantId ?? 0;

            var tomorrow = lesson.StartDate;
            var status = true;

            while (status)
            {
                var day = (int)tomorrow.DayOfWeek;
                if (resource.DayAndHourList != null)
                {
                    var dayList = resource.DayAndHourList
                        .Where(i => i.Day == day)
                        .ToList();

                    if (dayList.Count > 0)
                    {
                        if (startEnds.Count < lessonsCount)
                        {
                            var startTime = TimeSpan.Parse(dayList[0].DayStartTime);
                            var finishTime = TimeSpan.Parse(dayList[0].DayFinishTime);
                            var startEnd = new StartEnd()
                            {
                                EndDate = DateTime.SpecifyKind(new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, finishTime.Hours, finishTime.Minutes, finishTime.Seconds), DateTimeKind.Utc),
                                StartDate = DateTime.SpecifyKind(new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, startTime.Hours, startTime.Minutes, startTime.Seconds), DateTimeKind.Utc)
                            };
                            startEnds.Add(startEnd);

                            var resultDays = resultDaysAndHours
                                .Where(i => i.Day == day)
                                .ToList();

                            if (resultDays.Count == 0)
                            {
                                var dayAndHours = new DayAndHours
                                {
                                    Day = day,
                                    DayFinishTime = dayList[0].DayFinishTime,
                                    DayStartTime = dayList[0].DayStartTime
                                };
                                resultDaysAndHours.Add(dayAndHours);
                            }
                            tomorrow = tomorrow.AddDays(1);
                        }
                        else
                        {
                            status = false;
                            break;
                        }
                    }
                    else
                    {
                        try
                        {
                            tomorrow = tomorrow.AddDays(1);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex);
                        }
                    }
                }
            }

            var successResult = true;
            var classroom = await _context.PackageClassrooms
                .Include(i => i.Classroom)
                .Include(i => i.Lesson)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.LessonId == lesson.LessonId, cancellationToken);

            var classroomId = classroom.ClassroomId;
            var classroomMaxCapacity = classroom.Classroom.Quta;
            var lessonMaxCapacity = classroom.MaxCapacity;
            var lessonMinCapacity = classroom.MinCapacity;
            var classroomPriority = classroom.Priority;
            foreach (var item in startEnds.TakeWhile(item => successResult))
            {
                successResult = true;
                var day = (int)item.StartDate.DayOfWeek;
                var timeSpanStart = TimeSpan.Parse(item.StartDate.ToShortTimeString());
                var timeSpanFinish = TimeSpan.Parse(item.EndDate.ToShortTimeString());

                var educatorWorkingHours = await _context.EducatorDaysHours
                    .AsNoTracking()
                    .Where(i =>
                        i.EducatorId == lesson.EducatorId &&
                        i.Day == day &&
                        i.StartTime <= timeSpanStart && i.FinishTime >= timeSpanFinish)
                    .ToListAsync(cancellationToken);

                if (educatorWorkingHours.Count == 0)
                {
                    var response = new FilterResponse()
                    {
                        ClassroomId = classroomId,
                        ClassroomName = classroom.Classroom.ClassromName,
                        LessonStart = item.StartDate,
                        LessonFinish = item.EndDate.AddMinutes(duration),
                        Priority = 0,
                        ClassroomCapacity = classroom.Classroom.Quta,
                        CustomerCount = 0,
                        IsClosed = true,
                        LessonCapacity = classroom.MaxCapacity,
                        Description = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
                        LessonName = currentLesson.LessonName,
                        Reason = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
                        UnicKey = resource.UnicKey
                    };
                    foreach (var resultItem in filterResponses
                                 .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                 .ToList())
                    {
                        filterResponses.Remove(resultItem);
                    }
                    filterResponses.Add(response);
                    successResult = false;
                    break;
                }
                if (!successResult)
                {
                    break;
                }
                var list = await _context.ActualCustomerLessons
                    .AsNoTracking()
                    .Include(i => i.Lesson)
                    .Where(i =>
                        i.StartDate <= DateTime.SpecifyKind(item.StartDate, DateTimeKind.Utc) 
                        && i.FinishDate >= DateTime.SpecifyKind(item.EndDate, DateTimeKind.Utc)
                        || i.StartDate <= DateTime.SpecifyKind(item.StartDate, DateTimeKind.Utc) 
                        && i.FinishDate >= DateTime.SpecifyKind(item.StartDate.AddMinutes(duration), DateTimeKind.Utc)).
                    Where(i => i.ClassroomId == classroomId && i.LessonId == lesson.LessonId && i.CompanyId == resource.CompanyId)
                    .ToListAsync(cancellationToken);

                if (list.Count > 0)
                {
                    var customerCountQuery = from customer in list
                                             group customer by customer.CustomerId into x
                                             select new
                                             {
                                                 groupedCutomer = x.Key,
                                                 groupedCount = x.Count()
                                             };

                    var customerCount = customerCountQuery.Count();
                    if (classroomMaxCapacity > customerCount)
                    {
                        foreach (var itemList in list)
                        {
                            if (participantId == (int)ParticipantEnum.KapaliGrub)
                            {
                                var response = new FilterResponse()
                                {
                                    ClassroomId = classroomId,
                                    ClassroomName = classroom.Classroom.ClassromName,
                                    LessonStart = item.StartDate,
                                    LessonFinish = item.EndDate.AddMinutes(duration),
                                    Priority = 0,
                                    ClassroomCapacity = classroom.Classroom.Quta,
                                    CustomerCount = customerCount,
                                    IsClosed = true,
                                    LessonCapacity = classroom.MaxCapacity,
                                    Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)} " +
                                                  $"{currentLesson.LessonName.Trim()} " +
                                                  $" Sınıf Kontenjan:{customerCount}/{classroom.Classroom.Quta} (KAPALI GRUB VAR)",
                                    LessonName = currentLesson.LessonName,
                                    Reason = "KAPALI GRUB VAR",
                                    UnicKey = resource.UnicKey
                                };
                                foreach (var resultItem in filterResponses
                                             .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                             .ToList())
                                {
                                    filterResponses.Remove(resultItem);
                                }
                                filterResponses.Add(response);
                                successResult = false;
                                break;
                            }
                            else
                            {
                                if (lessonMaxCapacity > customerCount && customerCount >= lessonMinCapacity) //dersligin kotasi musait mi? 
                                {
                                    if (filterResponses.Count < lessonsCount)
                                    {
                                        if (lesson.LessonPackageId == itemList.LessonPackageId)
                                        {
                                            var response = new FilterResponse
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = classroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = classroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = false,
                                                LessonCapacity = classroom.MaxCapacity,
                                                Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()}" +
                                                              $" ({classroomPriority}. Öncelikli)" +
                                                              $" Sınıf Kontenjan:{customerCount}/{classroom.Classroom.Quta}" +
                                                              $" Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (MÜSAİT)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "MÜSAİT",
                                                UnicKey = resource.UnicKey,
                                                LessonDetailId = resource.CurrentLessonId,
                                                CustomerId = resource.CustomerId,
                                                PackageId = lesson.LessonPackageId,
                                                resultDaysAndHours = resultDaysAndHours
                                            };
                                            filterResponses.Add(response);
                                            break;
                                        }
                                        else
                                        {
                                            var response = new FilterResponse()
                                            {
                                                ClassroomId = classroomId,
                                                ClassroomName = classroom.Classroom.ClassromName,
                                                LessonStart = itemList.StartDate,
                                                LessonFinish = itemList.FinishDate,
                                                Priority = classroomPriority,
                                                ClassroomCapacity = classroom.Classroom.Quta,
                                                CustomerCount = customerCount,
                                                IsClosed = true,
                                                LessonCapacity = classroom.MaxCapacity,
                                                Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()} " +
                                                              $"({classroomPriority}. Öncelikli)" +
                                                              $" Sınıf Kontenjan:{customerCount}/{classroom.Classroom.Quta} " +
                                                              $"Ders Kontenjan: {customerCount}/{lessonMaxCapacity} " +
                                                              $"(SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR)",
                                                LessonName = currentLesson.LessonName,
                                                Reason = "SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR",
                                                UnicKey = resource.UnicKey
                                            };
                                            foreach (var resultItem in filterResponses.Where(i => i.ClassroomId == classroomId && i.IsClosed == false).ToList())
                                            {
                                                filterResponses.Remove(resultItem);
                                            }
                                            filterResponses.Add(response);
                                            successResult = false;
                                            break;
                                        }
                                    }
                                    else if (filterResponses.Count == lessonsCount)
                                    {
                                        successResult = false;
                                        break;
                                    }
                                    else
                                    {
                                        filterResponses = [];
                                        successResult = false;

                                        break;
                                    }
                                }
                                else
                                {
                                    var response = new FilterResponse()
                                    {
                                        ClassroomId = classroomId,
                                        ClassroomName = classroom.Classroom.ClassromName,
                                        LessonStart = itemList.StartDate,
                                        LessonFinish = itemList.FinishDate,
                                        Priority = classroomPriority,
                                        ClassroomCapacity = classroom.Classroom.Quta,
                                        CustomerCount = customerCount,
                                        IsClosed = true,
                                        LessonCapacity = classroom.MaxCapacity,
                                        Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)} {itemList.Lesson.LessonName.Trim()}" +
                                                      $" ({classroomPriority}. Öncelikli)" +
                                                      $" Sınıf Kontenjan:{customerCount}/{classroom.Classroom.Quta} " +
                                                      $"Ders Kontenjan: {customerCount}/{lessonMaxCapacity} (DERS KONTENJANI DOLMUŞ)",
                                        LessonName = currentLesson.LessonName,
                                        Reason = "DERS KONTENJANI DOLMUŞ",
                                        UnicKey = resource.UnicKey
                                    };
                                    foreach (var resultItem in filterResponses
                                                 .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                                 .ToList())
                                    {
                                        filterResponses.Remove(resultItem);
                                    }
                                    filterResponses.Add(response);
                                    successResult = false;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        var response = new FilterResponse()
                        {
                            ClassroomId = classroomId,
                            ClassroomName = classroom.Classroom.ClassromName,
                            LessonStart = item.StartDate,
                            LessonFinish = item.EndDate.AddMinutes(duration),
                            Priority = 0,
                            ClassroomCapacity = classroom.Classroom.Quta,
                            CustomerCount = customerCount,
                            IsClosed = true,
                            LessonCapacity = classroom.MaxCapacity,
                            Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)}" +
                                          $" {currentLesson.LessonName.Trim()} " +
                                          $" Sınıf Kontenjan:{customerCount}/{classroom.Classroom.Quta} (SINIF KONTENJANI DOLMUŞ)",
                            LessonName = currentLesson.LessonName,
                            Reason = "SINIF KONTENJANI DOLMUŞ",
                            UnicKey = resource.UnicKey
                        };
                        foreach (var resultItem in filterResponses
                                     .Where(i => i.ClassroomId == classroomId && i.IsClosed == false)
                                     .ToList())
                        {
                            filterResponses.Remove(resultItem);
                        }
                        filterResponses.Add(response);
                        successResult = false;
                        break;
                    }
                }
                else
                {
                    if (filterResponses.Count >= lessonsCount) continue;
                    var response = new FilterResponse
                    {
                        ClassroomId = classroomId,
                        ClassroomName = classroom.Classroom.ClassromName,
                        LessonStart = item.StartDate,
                        LessonFinish = item.EndDate.AddMinutes(duration),
                        Priority = classroom.Priority,
                        ClassroomCapacity = classroom.Classroom.Quta,
                        CustomerCount = 0,
                        IsClosed = false,
                        LessonCapacity = classroom.MaxCapacity,
                        Description = $"{classroom.Classroom.ClassromName} - {item.StartDate} - {item.StartDate.AddMinutes(duration)}" +
                                      $" {currentLesson.LessonName.Trim()} " +
                                      $"({classroom.Priority}. Öncelikli) Sınıf Kontenjan: 0/{classroom.Classroom.Quta} (MÜSAİT)",
                        LessonName = currentLesson.LessonName,
                        Reason = "MÜSAİT",
                        UnicKey = resource.UnicKey,
                        LessonDetailId = resource.CurrentLessonId,
                        CustomerId = resource.CustomerId,
                        PackageId = lesson.LessonPackageId,
                        resultDaysAndHours = resultDaysAndHours
                    };
                    filterResponses.Add(response);
                }
            }
        }

        return filterResponses;
    }

    public async Task<FilterResponse> UpdateChangeProgram(List<FilterResponse> filterResponses, CancellationToken cancellationToken)
    {
        var responses = filterResponses;
        var currentLessons = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(i => i.UnicStrId == responses[0].UnicKey)
            .ToListAsync(cancellationToken);

        var lesson = await _context.ActualCustomerLessons
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CustomerLessonDetailId == filterResponses[0].LessonDetailId, cancellationToken);

        var infoBasic = await _context.CustomerPackageBasicInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.LessonPackageId == filterResponses[0].PackageId &&
                i.CustomerId == filterResponses[0].CustomerId &&
                i.ClassroomId == filterResponses[0].ClassroomId, cancellationToken);

        if (lesson is not null)
        {
            var index = currentLessons.IndexOf(lesson);
            currentLessons = [.. currentLessons
                .Skip(index)
                .OrderBy(i => i.StartDate)];

            filterResponses = [.. filterResponses.
                OrderBy(i => i.LessonStart)];

            for (var i = 0; i < currentLessons.Count; i++)
            {
                currentLessons[i].StartDate = filterResponses[i].LessonStart;
                currentLessons[i].FinishDate = filterResponses[i].LessonFinish;
                currentLessons[i].ClassroomId = filterResponses[i].ClassroomId;
                _context.ActualCustomerLessons.Update(currentLessons[i]);
            }
            await _unitOfWork.ComplateAsync(cancellationToken);
        }

        currentLessons = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(i => i.UnicStrId == filterResponses[0].UnicKey)
            .ToListAsync(cancellationToken);

        var minStartDate = currentLessons.Min(i => i.StartDate);
        var maxFinishDate = currentLessons.Max(i => i.FinishDate);
        infoBasic.StartDate = minStartDate;
        infoBasic.FinishDate = maxFinishDate;

        _context.CustomerPackageBasicInfos.Update(infoBasic);
        await _unitOfWork.ComplateAsync(cancellationToken);

        return filterResponses[0];
    }

    public async Task<IEnumerable<CustomerLessonTotalResource>> TotalCustomerLessons(long companyId, CancellationToken cancellationToken)
    {
        var list = new List<CustomerLessonTotalResource>();
        var result = from l in _context.CustomerPackageBasicInfos
                     where l.CompanyId == companyId
                     group l by new
                     {
                         l.CustomerId
                     }
            into g
                     select new
                     {
                         g.Key.CustomerId,
                         myCount = g.Count()
                     };

        foreach (var item in result.ToList())
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(i => i.Id == item.CustomerId, cancellationToken);

            if (customer is null) continue;

            var totalResource = new CustomerLessonTotalResource()
            {
                CustomerId = item.CustomerId,
                Total = item.myCount,
                CustomerName = customer.Name + " " + customer.Surname
            };
            list.Add(totalResource);
        }
        return list;
    }

    public async Task<IEnumerable<TotalCustomerPackageDto>> TotalCustomerPackages(long companyId, CancellationToken cancellationToken)
    {
        var result = await _context.CustomerPackageBasicInfos
            .Where(i => i.CompanyId == companyId)
            .GroupBy(x => new { x.CustomerId, x.CompanyId })
            .Select(g => new TotalCustomerPackageDto
            {
                CustomerId = g.Key.CustomerId,
                Total = g.Count(),
                CreatedBy = g.Key.CompanyId,
                Name = g.Select(x => x.Customer.Name).FirstOrDefault(),
                Surname = g.Select(x => x.Customer.Surname).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return result;
    }
}

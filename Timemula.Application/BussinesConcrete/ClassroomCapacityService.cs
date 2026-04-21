using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Timemula.Domain;
using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Enums;

namespace Timemula.Application.BussinesConcrete;

public class ClassroomCapacityService(TimemulaDbContext context, ILogger<ClassroomCapacityService> logger) : IClassroomCapacityService
{
    private readonly TimemulaDbContext _context = context;

    /// <summary>
    /// Sınıf ve ders icin kapasite kurallarını kontrol eder.
    /// </summary>
    public async Task<ClassroomCapacityResult> CheckCapacity(
        long classroomId,
        long lessonId,
        DateTime start,
        DateTime end,
        int duration,
        long? customerId,
        long participantId, CancellationToken cancellationToken)
    {
        //Sınıfta kayıtlı dersleri al
        var lessons = await _context.ActualCustomerLessons
            .AsNoTracking()
            .Where(x => x.ClassroomId == classroomId)
            .Where(x =>
                x.StartDate <= start && x.FinishDate >= start ||
                x.StartDate <= end && x.FinishDate >= end ||
                x.StartDate >= start && x.FinishDate <= end ||
                x.StartDate <= start && x.FinishDate >= end
            )
            .Include(x => x.Lesson)
            .ToListAsync(cancellationToken);

        // derslere kayıtlı müşteri sayısı
        int customerCount = lessons
            .GroupBy(x => x.CustomerId)
            .Count();

        logger.LogInformation("ClassroomCapacityService: ClassroomId={ClassroomId}, LessonId={LessonId}, Start={Start}, End={End}, Duration={Duration}, CustomerId={CustomerId}, ParticipantId={ParticipantId}, CustomerCount={CustomerCount}",
            classroomId, lessonId, start, end, duration, customerId, participantId, customerCount);

        if (customerCount == 0)
            customerCount = 1;

        var classroom = await _context.Classrooms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == classroomId, cancellationToken);
        if (classroom == null)
        {
            return ClassroomCapacityResult.Error("CLASSROOM_NOT_FOUND");
        }

        int classCapacity = classroom.Quta;

        logger.LogInformation("ClassroomCapacityService: ClassroomId={ClassroomId}, ClassCapacity={ClassCapacity}",
            classroomId, classCapacity);

        // dersin max ve min kapasitesini al
        var pkgClass = await _context.PackageClassrooms
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ClassroomId == classroomId && x.LessonId == lessonId, cancellationToken);

        int maxLessonCapacity = pkgClass?.MaxCapacity ?? 0;
        int minLessonCapacity = pkgClass?.MinCapacity ?? 0;

        logger.LogInformation("ClassroomCapacityService: ClassroomId={ClassroomId}, LessonId={LessonId}, MaxLessonCapacity={MaxLessonCapacity}, MinLessonCapacity={MinLessonCapacity}",
            classroomId, lessonId, maxLessonCapacity, minLessonCapacity);

        //Grup dersi ise ve derse kayıtlı öğrenci varsa kapalı grup dersi
        if (participantId == (int)ParticipantEnum.Grub && lessons.Count > 0)
        {
            return ClassroomCapacityResult.ClosedGroup(lessons.Count, classCapacity);
        }

        // ders ve sınıf kapasitelerini kontrol et
        bool classHasSpace = classCapacity > customerCount;
        bool lessonHasSpace = maxLessonCapacity == 0 || maxLessonCapacity > customerCount;
        bool lessonOverMin = customerCount >= minLessonCapacity;

        logger.LogInformation("ClassroomCapacityService: ClassroomId={ClassroomId}, LessonId={LessonId}, ClassHasSpace={ClassHasSpace}, LessonHasSpace={LessonHasSpace}, LessonOverMin={LessonOverMin}",
            classroomId, lessonId, classHasSpace, lessonHasSpace, lessonOverMin);

        if (!classHasSpace)
        {
            // sınıfın maksimum kapasitesi dolmuş
            return ClassroomCapacityResult.ClassFull(customerCount, classCapacity);
        }

        if (!lessonHasSpace)
        {
            // dersin maksimum kapasitesi dolmuş
            return ClassroomCapacityResult.LessonFull(customerCount, maxLessonCapacity);
        }

        if (!lessonOverMin)
        {
            // dersin minimum kapasitesi sağlanamıyor
            return ClassroomCapacityResult.LessonBelowMinimum(customerCount, minLessonCapacity);
        }

        // baska bir ders çalışıyor mu kontrol et
        var differentLesson = lessons.FirstOrDefault(x => x.LessonId != lessonId);
        if (differentLesson != null)
        {
            // farklı bir ders çalışıyor
            return ClassroomCapacityResult.DifferentLessonRunning(
                differentLesson.Lesson?.LessonName ?? "OTHER",
                customerCount,
                classCapacity,
                maxLessonCapacity);
        }

        // müsait
        return ClassroomCapacityResult.Available(customerCount, classCapacity, maxLessonCapacity);
    }
}

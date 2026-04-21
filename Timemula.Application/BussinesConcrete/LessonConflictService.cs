using Microsoft.EntityFrameworkCore;
using Timemula.Domain;
using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessResults;

namespace Timemula.Application.BussinesConcrete;

public class LessonConflictService(TimemulaDbContext context) : ILessonConflictService
{
    private readonly TimemulaDbContext _context = context;


    /// <summary>
    /// Belirtilen zaman diliminde bir sınıfta çakışan bir ders olup olmadığını tespit eder.
    /// </summary>
    public async Task<LessonConflictResult> DetectConflict(long classroomId, long lessonId, DateTime start, DateTime end, 
        int duration, CancellationToken cancellationToken)
    {
        // baslangıç ve bitiş zamanlarını kullanarak genişletilmiş bitiş zamanını hesapla
        var extendedEnd = start.AddMinutes(duration);


        // belirtilen sınıfta çakışan dersleri sorgula
        var conflicts = await _context.ActualCustomerLessons
        .AsNoTracking()
        .Where(x => x.ClassroomId == classroomId)
        .Where(x =>
        // saatler mevcut baslangici kapsiyor mu?
        x.StartDate <= start && x.FinishDate >= start ||
        // mevcut bitis saati bizim blok bitisimizi kapsiyor mu?
        x.StartDate <= extendedEnd && x.FinishDate >= extendedEnd ||
        // saatler tamamen bizim blok icinde mi?
        x.StartDate >= start && x.FinishDate <= extendedEnd ||
        // saatler tamamen bizim blok disinda mi?
        x.StartDate <= start && x.FinishDate >= extendedEnd
        )
        .Include(x => x.Lesson)
        .ToListAsync(cancellationToken);


        if (conflicts.Count == 0)
        {
            return new LessonConflictResult
            {
                HasConflict = false
            };
        }


        // bu noktada en az bir çakışma var
        var first = conflicts.First();
        // çakışan dersin aynı ders olup olmadığını kontrol et
        bool isSameLesson = first.LessonId == lessonId;

        return new LessonConflictResult
        {
            HasConflict = true,
            IsSameLesson = isSameLesson,
            ConflictingLesson = first.Lesson?.LessonName,
            ConflictingStart = first.StartDate,
            ConflictingEnd = first.FinishDate
        };
    }
}

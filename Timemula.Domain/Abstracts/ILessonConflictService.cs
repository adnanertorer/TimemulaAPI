using Timemula.Domain.BusinessResults;

namespace Timemula.Domain.Abstracts;

public interface ILessonConflictService
{
    Task<LessonConflictResult> DetectConflict(long classroomId, long lessonId, DateTime start, DateTime end, int duration, CancellationToken cancellationToken);
}

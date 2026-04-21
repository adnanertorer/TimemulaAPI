using Timemula.Domain.BusinessResults;

namespace Timemula.Domain.Abstracts;

public interface IClassroomCapacityService
{
    Task<ClassroomCapacityResult> CheckCapacity(long classroomId, long lessonId, DateTime start,
        DateTime end, int duration, long? customerId, long participantId, CancellationToken cancellationToken);
}

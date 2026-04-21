using Timemula.Domain.BusinessDtos;

namespace Timemula.Domain.BusinessResults;

public class FilterResponse
{
    public DateTime LessonStart { get; set; }
    public DateTime LessonFinish { get; set; }
    public long ClassroomId { get; set; }
    public required string ClassroomName { get; set; }
    public int Priority { get; set; }
    public bool IsClosed { get; set; }
    public int CustomerCount { get; set; }
    public int ClassroomCapacity { get; set; }
    public int LessonCapacity { get; set; }
    public string? Description { get; set; }
    public required string LessonName { get; set; }
    public required string Reason { get; set; }
    public required string UnicKey { get; set; }
    public long? LessonDetailId { get; set; }
    public List<DayAndHours>? resultDaysAndHours { get; set; } = [];
    public long? CustomerId { get; set; }
    public long? PackageId { get; set; }
    public bool IsAvailable { get; set; }
}
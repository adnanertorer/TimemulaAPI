using Timemula.Domain.BusinessDtos;

namespace Timemula.Application.Dtos;

public class ChangePackageResource
{
    public long CurrentLessonId { get; set; }
    public List<DayAndHours>? DayAndHourList { get; set; }
    public long CustomerId { get; set; }
    public string? UnicKey { get; set; }
    public long CompanyId { get; set; }
}

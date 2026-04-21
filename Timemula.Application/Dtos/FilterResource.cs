
namespace Timemula.Application.Dtos;

public class FilterResource
{
    public string? PacketHour { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public long LessonId { get; set; }
    public long PackageId { get; set; }
    public List<DayOf>? Days { get; set; }
    public string? UnicKey { get; set; }
    public long EducatorId { get; set; }
    public long CompanyId { get; set; }
}

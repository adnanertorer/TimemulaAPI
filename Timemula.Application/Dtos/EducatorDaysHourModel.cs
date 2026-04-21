namespace Timemula.Application.Dtos;

public class EducatorDaysHourModel
{
    public long Id { get; set; }
    public long EducatorId { get; set; }
    public int Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan FinishTime { get; set; }
}

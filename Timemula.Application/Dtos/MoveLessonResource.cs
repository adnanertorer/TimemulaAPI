namespace Timemula.Application.Dtos;

public class MoveLessonResource
{
    public int CurrentLessonId { get; set; }
    public DateTime RequestDate { get; set; }
    public string RequestStartTime { get; set; }
    public string RequsetFinishTime { get; set; }
    public int CustomerId { get; set; }
    public string UnicKey { get; set; }
}

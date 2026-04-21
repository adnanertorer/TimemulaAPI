namespace Timemula.Application.Dtos;

public class LessonMoveRequestResource
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public int ClassroomId { get; set; }
}

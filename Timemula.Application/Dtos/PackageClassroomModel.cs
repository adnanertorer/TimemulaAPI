namespace Timemula.Application.Dtos;

public class PackageClassroomModel
{
    public long Id { get; set; }
    public long ClassroomId { get; set; }
    public long LessonId { get; set; }
    public int MinCapacity { get; set; }
    public int MaxCapacity { get; set; }
    public int Priority { get; set; }
}

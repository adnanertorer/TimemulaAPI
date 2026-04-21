using Timemula.Domain.Entities;

namespace Timemula.Application.Dtos;

public class EducatorCostProgramDto
{
    public long LessonPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string ClassromName { get; set; } = string.Empty;
    public long LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public string LessonPackageName { get; set; } = string.Empty;
    public int TotalCustomer { get; set; }
    public int ClassroomQuta { get; set; }
    public int MinCapacity { get; set; }
    public int MaxCapacity { get; set; }
    public long CreatedBy { get; set; }
}

namespace Timemula.Application.Dtos;

public class LessonEducatorModel
{
    public long Id { get; set; }
    public long StaffId { get; set; }
    public bool IsActive { get; set; } = true;
    public long LessonId { get; set; }
    public decimal SeansPrice { get; set; }
}

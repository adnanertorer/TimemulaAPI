namespace Timemula.Application.Dtos;

public class SetEducatorPaymentResource
{
    public DateTime CurrentDate { get; set; }
    public long LessonId { get; set; }
    public long EducatorId { get; set; }
    public long CompanyId { get; set; }
}

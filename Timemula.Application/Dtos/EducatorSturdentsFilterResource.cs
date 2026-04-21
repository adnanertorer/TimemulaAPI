namespace Timemula.Application.Dtos;

public class EducatorSturdentsFilterResource
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public int CompanyId { get; set; }
}

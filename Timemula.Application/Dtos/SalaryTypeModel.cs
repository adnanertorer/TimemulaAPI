namespace Timemula.Application.Dtos;

public class SalaryTypeModel
{
    public int Id { get; set; }
    public string SalaryTypeName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

namespace Timemula.Application.Dtos;

public class StaffTypeModel
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public string StaffTypeName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

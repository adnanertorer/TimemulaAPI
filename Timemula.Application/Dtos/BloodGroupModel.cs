namespace Timemula.Application.Dtos;

public class BloodGroupModel
{
    public int Id { get; set; }
    public string BloodGroupName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

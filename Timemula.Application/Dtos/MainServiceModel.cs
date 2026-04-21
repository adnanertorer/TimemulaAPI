namespace Timemula.Application.Dtos;

public class MainServiceModel
{
    public long Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

namespace Timemula.Application.Dtos;

public class SubServiceModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public long MainServiceId { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

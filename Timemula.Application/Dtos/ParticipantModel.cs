namespace Timemula.Application.Dtos;

public class ParticipantModel
{
    public long Id { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

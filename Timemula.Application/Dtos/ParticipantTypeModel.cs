namespace Timemula.Application.Dtos;

public class ParticipantTypeModel
{
    public long Id { get; set; }
    public string ParticipantTypeName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

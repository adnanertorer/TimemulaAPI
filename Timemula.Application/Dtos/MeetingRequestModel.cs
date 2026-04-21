namespace Timemula.Application.Dtos;

public class MeetingRequestModel
{
    public long Id { get; set; }
    public string RequestByName { get; set; }
    public DateTime MeetingDate { get; set; }
    public string Title { get; set; }
    public string RequestDescription { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long CreatedBy { get; set; }
    public bool IsDone { get; set; } = false;
    public int RelationStaff { get; set; }
}

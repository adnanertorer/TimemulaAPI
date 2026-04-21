namespace Timemula.Application.Dtos;

public class SubServiceClassroomModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public long SubServiceId { get; set; }
    public long ClassroomId { get; set; }
    public int Priority { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

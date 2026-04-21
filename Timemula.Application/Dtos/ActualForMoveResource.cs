namespace Timemula.Application.Dtos;

public class ActualForMoveResource
{
    public long OldId { get; set; }
    public long? NewId { get; set; }
    public int ClassroomId { get; set; }
    public int EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public long CompanyId { get; set; }
}

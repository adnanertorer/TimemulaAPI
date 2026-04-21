namespace Timemula.Application.Dtos;

public class ParentTypeModel
{
    public long Id { get; set; }
    public string ParentTypeName { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}

namespace Timemula.Application.Dtos;

public class DiseaseMainModel
{
    public long Id { get; set; }
    public string DiseaseCategoryName { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}

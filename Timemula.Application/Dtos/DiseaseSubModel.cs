namespace Timemula.Application.Dtos;

public class DiseaseSubModel
{
    public long Id { get; set; }
    public long DiaseMainId { get; set; }
    public string DiaseName { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
    public bool IsRequiredDescription { get; set; } = false;
}

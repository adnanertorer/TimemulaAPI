namespace Timemula.Application.Dtos;

public class ArtPackageResource
{
    public string ArtPackageName { get; set; } = null!;
    public long CategoryId { get; set; }
    public string? Description { get; set; }
    public decimal? Discount { get; set; }
    public int Duration { get; set; }
    public long Id { get; set; }    
    public bool? IsActive { get; set; }
    public long LessonId { get; set; }
    public int MaxCapacity { get; set; }
    public long ParticipantId { get; set; }
    public long ParticipantTypeId { get; set; }
    public int SeanceCount { get; set; }
    public decimal SeancePrice { get; set; }
    public long SubCategoryId { get; set; }
    public decimal UnitPrice { get; set; }
}

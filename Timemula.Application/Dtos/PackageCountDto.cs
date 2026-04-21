namespace Timemula.Application.Dtos;

public class PackageCountDto
{
    public string ArtPackageName { get; set; } = string.Empty;
    public int SubCategoryCount { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;
    public int PackageCount { get; set; }
    public int SeanceCount { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public string LessonName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public long CompanyId { get; set; }
}

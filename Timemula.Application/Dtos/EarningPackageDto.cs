namespace Timemula.Application.Dtos;

public class EarningPackageDto
{
    public string RelatingId { get; set; } = string.Empty;
    public decimal Debt { get; set; }

    public long LessonPackageId { get; set; }
    public string LessonPackageName { get; set; } = string.Empty;

    public long CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public long SubCategoryId { get; set; }
    public string SubCategoryName { get; set; } = string.Empty;

    public string LessonName { get; set; } = string.Empty;

    public long CreatedBy { get; set; }
}


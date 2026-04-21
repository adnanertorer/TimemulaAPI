using Timemula.WebApi.Domain.Resources;

namespace Timemula.Application.Dtos;

public class SubCategoryModel
{
    public required long CategoryId { get; set; }
    public required string Name { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public long Id { get; set; }
    public CategoryModel? Category { get; set; }
}

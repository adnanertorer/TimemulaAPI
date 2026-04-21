namespace Timemula.Application.Dtos;

public class ProductModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; } = true;
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
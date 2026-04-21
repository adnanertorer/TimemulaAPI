using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Product : IAuditEntity
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? ProductPhoto { get; set; }

    public Company Company { get; set; }
}

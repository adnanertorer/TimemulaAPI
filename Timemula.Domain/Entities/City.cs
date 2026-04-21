namespace Timemula.Domain.Entities;

public class City 
{
    public int Id { get; set; }
    public string Name { get; set; }

    public ICollection<Company> Companies { get; set; } = new HashSet<Company>();
    public ICollection<District> Districts { get; set; } = new HashSet<District>();
}

namespace Timemula.Domain.Entities;

public class District 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CityId { get; set; }

    public City City { get; set; }

    public ICollection<Company> Companies { get; set; } = new List<Company>();
}

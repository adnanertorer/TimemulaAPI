namespace Timemula.Application.Dtos;

public class FilterCustomer
{
    public string? IdentityNumber { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public int? Gender { get; set; }
    public int? IsAdult { get; set; }
    public string? Address { get; set; }
    public long CompanyId { get; set; }
}

namespace Timemula.Application.Dtos;

public class TotalCustomerPackageDto
{
    public long CustomerId { get; set; }
    public int Total { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public long CreatedBy { get; set; }
}

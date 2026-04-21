namespace Timemula.Application.Dtos;

public class CustomerHealthModel
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long? MainDiseaseId { get; set; }
    public long? SubDiseaseId { get; set; }
    public string Description { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

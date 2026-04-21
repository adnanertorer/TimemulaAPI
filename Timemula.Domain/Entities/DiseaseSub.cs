using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class DiseaseSub : IAuditEntity
{
    public long Id { get; set; }
    public long DiseaseMainId { get; set; }
    public string DiseaseName { get; set; }
    public bool IsActive { get; set; }
    public required string Description { get; set; }
    public bool IsRequiredDescription { get; set; }


    public DiseaseMain DiseaseMain { get; set; }
    public Company Company { get; set; }

    public ICollection<CustomerHealth> CustomerHealths { get; set; } = new HashSet<CustomerHealth>();
}

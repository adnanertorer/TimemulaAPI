using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerHealth : IAuditEntity
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long? MainDiseaseId { get; set; }
    public long? SubDiseaseId { get; set; }
    public string Description { get; set; }

    public Customer Customer { get; set; }
    public DiseaseMain? DiseaseMain { get; set; }
    public DiseaseSub? DiseaseSub { get; set; }
    public Company Company { get; set; }

}

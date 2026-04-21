using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerDay : IAuditEntity
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long BasicInfoId { get; set; }
    public string? DaysArray { get; set; }
    public string? UniqKey { get; set; }

    public Customer Customer { get; set; }
}

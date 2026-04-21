using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class PaymentType : IAuditEntity
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public required string PaymentTypeName { get; set; }

    public Company Company  { get; set; }
}
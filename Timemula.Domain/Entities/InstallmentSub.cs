using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class InstallmentSub : IAuditEntity
{
    public long Id { get; set; }
    public long InstallmentMainId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public bool IsPayment { get; set; }
    public DateTime? PaymentAt { get; set; }

    public InstallmentMain InstallmentMain { get; set; }
    public Company Company { get; set; }
}

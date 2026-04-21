using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerInstallment : IAuditEntity // eski tutar eklenecek
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public int TotalInstallment { get; set; } // taksit sayısı
    public int DayNumber { get; set; }
    public decimal Interest { get; set; } // vade farkı yüzde oran
    public bool IsPackage { get; set; }
    public long ServiceId { get; set; }
    public decimal Amount { get; set; }
    public bool IsManuel { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string RelatingId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; }
}

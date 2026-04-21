using System;
namespace Timemula.Application.Dtos;

public class CustomerInstallmentModel
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } // Name + Surname
    public int TotalInstallment { get; set; }
    public int DayNumber { get; set; }
    public decimal Interest { get; set; }
    public bool IsPackage { get; set; }
    public long ServiceId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public long? CreatedBy { get; set; }
}

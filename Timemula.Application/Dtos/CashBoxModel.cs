using System;
namespace Timemula.Application.Dtos;

public class CashBoxModel
{
    public long Id { get; set; }
    public string CashBoxName { get; set; }
    public int CashBoxType { get; set; }
    public string Iban { get; set; }
    public string BankAccountNumber { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? ChangedBy { get; set; }
    public DateTime? ChangedAt { get; set; }
}

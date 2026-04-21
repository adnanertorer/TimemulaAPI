namespace Timemula.Application.Dtos;

public class FilterAccounting
{
    public long CustomerId { get; set; }
    public long TransactionTypeId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? FinishTime { get; set; }
    public int CustomerType { get; set; }
    public long CompanyId { get; set; }
}

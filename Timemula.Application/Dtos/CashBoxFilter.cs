namespace Timemula.Application.Dtos
{
    public class CashBoxFilter
    {
        public int CashBoxId { get; set; }
        public int TransactionTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public long CompanyId { get; set; }
    }
}

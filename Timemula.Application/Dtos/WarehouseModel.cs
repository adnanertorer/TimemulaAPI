namespace Timemula.Application.Dtos;

public class WarehouseModel
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public int PrType { get; set; }
    public int Amount { get; set; }
    public decimal Cost { get; set; }
    public decimal UnitPrice { get; set; }
    public int CurrentAccount { get; set; }
    public decimal? Discount { get; set; }
}
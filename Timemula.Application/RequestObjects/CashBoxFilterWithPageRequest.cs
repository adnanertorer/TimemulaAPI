using Adoroid.Core.Application.Requests;
using Timemula.Application.Dtos;

namespace Timemula.Application.RequestObjects;

public class CashBoxFilterWithPageRequest
{
    public required CashBoxFilter CashBoxFilter { get; set; }
    public required PageRequest PageRequest { get; set; }
    public long? CompanyId { get; set; }
}

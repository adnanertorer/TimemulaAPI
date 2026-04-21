using Adoroid.Core.Application.Requests;

namespace Timemula.Application.Dtos;

public class PageRequestWithFilterAccounting
{
    public FilterAccounting FilterAccounting { get; set; }
    public PageRequest PageRequest { get; set; }
}

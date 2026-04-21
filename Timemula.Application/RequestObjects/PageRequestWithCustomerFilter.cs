using Adoroid.Core.Application.Requests;
using Timemula.Application.Dtos;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithCustomerFilter
{
    public PageRequest PageRequest { get; set; }
    public FilterCustomer Filter { get; set; }
}

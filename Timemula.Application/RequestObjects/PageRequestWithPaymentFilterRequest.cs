using Adoroid.Core.Application.Requests;
using Timemula.Application.Dtos;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithPaymentFilterRequest
{
    public required PageRequest PageRequest { get; set; }
    public required PaymentFilter PaymentFilter { get; set; }
}

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithInstallmentMainIdRequest
{
    public long InstallmentId { get; set; }
    public required PageRequest PageRequest { get; set; }
}

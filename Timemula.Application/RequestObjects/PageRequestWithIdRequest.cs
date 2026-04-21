using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithIdRequest
{
    public required PageRequest PageRequest { get; set; }
    public long Id { get; set; }
}

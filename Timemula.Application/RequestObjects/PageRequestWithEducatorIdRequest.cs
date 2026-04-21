using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithEducatorIdRequest
{
    public required PageRequest PageRequest { get; set; }
    public required long EducatorId { get; set; }
}

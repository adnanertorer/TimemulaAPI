using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithCategoryIdRequest
{
    public required PageRequest PageRequest { get; set; }
    public long CategoryId { get; set; }
}

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestCategoryWithSubCategoryRequest
{
    public required PageRequest PageRequest { get; set; }
    public long CategoryId { get; set; }
    public long SubCategoryId { get; set; }
}

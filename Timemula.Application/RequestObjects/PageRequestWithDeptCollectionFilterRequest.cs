using Adoroid.Core.Application.Requests;
using Timemula.Application.Dtos;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithDeptCollectionFilterRequest
{
    public required PageRequest PageRequest { get; set; }
    public required DeptCollectionFilter Filter { get; set; } 
}

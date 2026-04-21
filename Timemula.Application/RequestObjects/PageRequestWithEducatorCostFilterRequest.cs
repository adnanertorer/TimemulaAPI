using Adoroid.Core.Application.Requests;
using Timemula.Application.Dtos;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithEducatorCostFilterRequest
{
    public required PageRequest PageRequest { get; set; }
    public required EducatorCostFilter Filter { get; set; }
}

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record GetListByPackageRequest(long CustomerId, string UnicStr, PageRequest PageRequest);

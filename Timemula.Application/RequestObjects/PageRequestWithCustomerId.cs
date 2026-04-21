using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record PageRequestWithCustomerId(long CustomerId, PageRequest PageRequest);

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record PageRequestWithCustomerIdAndUniqueKey(long CustomerId, PageRequest PageRequest, string UniqueKey);

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record PageRequestWithCompanyId(long CompanyId, PageRequest PageRequest);

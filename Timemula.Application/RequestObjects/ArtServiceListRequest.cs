using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record ArtServiceListRequest(long CompanyId, PageRequest PageRequest);

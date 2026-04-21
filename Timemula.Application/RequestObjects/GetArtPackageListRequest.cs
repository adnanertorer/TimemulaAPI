using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record GetArtPackageListRequest(int CategoryId, int SubCategoryId, PageRequest PageRequest);

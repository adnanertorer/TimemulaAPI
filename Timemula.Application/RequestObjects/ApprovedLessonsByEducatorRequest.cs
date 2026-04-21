using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record ApprovedLessonsByEducatorRequest(long EducatorId, PageRequest PageRequest);

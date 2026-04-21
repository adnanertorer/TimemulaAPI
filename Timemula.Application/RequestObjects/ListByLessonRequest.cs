using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record ListByLessonRequest(long LessonId, PageRequest PageRequest);

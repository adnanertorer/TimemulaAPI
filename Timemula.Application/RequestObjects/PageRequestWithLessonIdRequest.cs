using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public class PageRequestWithLessonIdRequest
{
    public required PageRequest PageRequest { get; set; }
    public long LessonId { get; set; }
}

using Adoroid.Core.Application.Requests;

namespace Timemula.Application.RequestObjects;

public record GetCurrentLessonSummaryRequest(PageRequest PageRequest, DateTime StartDate, DateTime FinishDate);

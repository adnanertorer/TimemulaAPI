namespace Timemula.Application.Dtos;

public class GroupedLessonResource
{
    public string ClassroomName { get; set; }
    public int ArtPackageId { get; set; }
    public string ArtPackageName { get; set; }
    public int LessonId { get; set; }
    public string LessonName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class MainLessonAndDates
{
    public string Name { get; set; }
    public LessonAndDates LessonAndDates { get; set; }
}

public class LessonAndDates
{
    public string Name { get; set; }
    public List<DateTime> LessonDates { get; set; }
}
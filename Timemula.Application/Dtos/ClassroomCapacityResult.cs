namespace Timemula.WebApi.Domain.Resources;

public class ClassroomCapacityResult
{
    public bool IsAvailable { get; set; }
    public bool IsClosedGroup { get; set; }
    public bool IsClassFull { get; set; }
    public bool IsLessonFull { get; set; }
    public bool IsDifferentLesson { get; set; }
    public bool IsBelowMinimum { get; set; }


    public string? LessonName { get; set; }
    public int CustomerCount { get; set; }
    public int ClassCapacity { get; set; }
    public int LessonCapacity { get; set; }


    public string Reason { get; set; } = "";


    public static ClassroomCapacityResult Available(int count, int classCap, int lessonCap) => new()
    {
        IsAvailable = true,
        CustomerCount = count,
        ClassCapacity = classCap,
        LessonCapacity = lessonCap,
        Reason = "MÜSAİT"
    };


    public static ClassroomCapacityResult ClosedGroup(int count, int classCap) => new()
    {
        IsClosedGroup = true,
        CustomerCount = count,
        ClassCapacity = classCap,
        Reason = "KAPALI GRUB VAR"
    };


    public static ClassroomCapacityResult ClassFull(int count, int classCap) => new()
    {
        IsClassFull = true,
        CustomerCount = count,
        ClassCapacity = classCap,
        Reason = "SINIF KONTENJANI DOLMUŞ"
    };


    public static ClassroomCapacityResult LessonFull(int count, int lessonCap) => new()
    {
        IsLessonFull = true,
        CustomerCount = count,
        LessonCapacity = lessonCap,
        Reason = "DERS KONTENJANI DOLMUŞ"
    };


    public static ClassroomCapacityResult DifferentLessonRunning(string lessonName, int count, int classCap, int lessonCap) => new()
    {
        IsDifferentLesson = true,
        LessonName = lessonName,
        CustomerCount = count,
        ClassCapacity = classCap,
        LessonCapacity = lessonCap,
        Reason = "SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR"
    };


    public static ClassroomCapacityResult LessonBelowMinimum(int count, int minCap) => new()
    {
        IsBelowMinimum = true,
        CustomerCount = count,
        LessonCapacity = minCap,
        Reason = "DERS MINIMUM KONTENJAN ALTINDA"
    };


    public static ClassroomCapacityResult Error(string reason) => new()
    {
        Reason = reason
    };
}

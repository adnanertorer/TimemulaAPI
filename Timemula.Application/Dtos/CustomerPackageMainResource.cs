namespace Timemula.Application.Dtos
{
    public class CustomerPackageMainResource
    {
        public int CustomerId { get; set; }
        public int LessonId  { get; set; }
        public int ClassroomId { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public string LessonName { get; set; }
        public string ClassroomName { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }

    }
}

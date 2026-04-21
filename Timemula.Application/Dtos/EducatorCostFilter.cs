namespace Timemula.Application.Dtos
{
    public class EducatorCostFilter
    {
        public long EducatorId { get; set; }
        public long LessonId { get; set; }
        public long CashBoxId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long PackageId { get; set; }
        public long CompanyId { get; set; }
    }
}

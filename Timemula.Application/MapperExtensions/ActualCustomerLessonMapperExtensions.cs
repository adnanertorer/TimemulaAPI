using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.MapperExtensions;

public static class ActualCustomerLessonMapperExtensions
{
    public static ActualCustomerLessonMainModel FromActualCustomerLesson(this ActualCustomerLesson source, 
        Dictionary<long, LessonPackage> artPackageDict,
        Dictionary<long, Classroom> classroomDict, 
        Dictionary<long, Lesson> lessonDict)
    {
        var artPackage = artPackageDict.TryGetValue(source.LessonPackageId, out var p) ? p : null;
        var classroom = classroomDict.TryGetValue(source.ClassroomId, out var c) ? c : null;
        var lessonDetail = lessonDict.TryGetValue(source.LessonId, out var l) ? l : null;

        return new ActualCustomerLessonMainModel
        {
            Id = source.Id,
            CustomerId = source.CustomerId,
            ArtPackageId = artPackage?.Id ?? 0,
            ClassroomId = classroom?.Id ?? 0,
            EducatorId = source.Staff.Id,
            StartDate = source.StartDate,
            FinishDate = source.FinishDate,
            IsDone = source.IsDone,
            CreatedBy = source.CreatedBy,
            CreatedAt = source.CreatedAt,
            LessonName = lessonDetail?.LessonName ?? "",
            LessonPhoto = lessonDetail?.LessonPhoto ?? "",
            ArtPackageName = artPackage?.LessonPackageName ?? "",
            SeanceCount = artPackage?.SeanceCount ?? 0,
            Name = source.Customer!.Name,
            Surname = source.Customer!.Surname,
            ClassromName = classroom?.ClassromName ?? "",
            Quta = classroom!.Quta,
            UnicStrId = source.UnicStrId,
            LessonId = lessonDetail?.Id ?? 0,
            EducatorName = $"{source.Staff.Name} {source.Staff.Surname}",
            IsMoved = source.IsMoved ?? false,
            IsPayedToEducator = source.IsPayedToEducator ?? false,
            IsCancel = source.IsCancel ?? false,
            CategoryName = artPackage?.Category?.CategoryName
                        ?? lessonDetail?.Category?.CategoryName
                        ?? string.Empty,
            SubCategoryName = artPackage?.SubCategory?.SubCategoryName
                        ?? lessonDetail?.SubCategory?.SubCategoryName
                        ?? string.Empty,
        };
    }
}

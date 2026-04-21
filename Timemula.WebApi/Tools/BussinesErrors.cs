using FluentValidation.Results;

namespace Timemula.WebApi.Tools;

public class BussinesErrors
{
    private static readonly string PersonIsAlreadyExistsMessage = "Person is already exists";
    private static readonly string PersonIsAlreadyExistsCode = "VP01";

    private static readonly string CategoryIsAlreadyExistsMessage = "Category is already exists";
    private static readonly string CategoryIsAlreadyExistsCode = "VC01";

    private static readonly string CategoryNotFoundMessage = "Category not found";
    private static readonly string CategoryNotFoundCode = "VC02";

    private static readonly string SubCategoryIsAlreadyExistsMessage = "SubCategory is already exists";
    private static readonly string SubCategoryIsAlreadyExistsCode = "VSC01";

    private static readonly string SubCategoryNotFoundMessage = "SubCategory not found";
    private static readonly string SubCategoryNotFoundCode = "VSC02";

    private static readonly string LessonEducatorIsAlreadyExistsMessage = "Lesson Educator is already exists";
    private static readonly string LessonEducatorIsAlreadyExistsCode = "VLE01";

    private static readonly string LessonEducatorNotFoundMessage = "Lesson Educator not found";
    private static readonly string LessonEducatorNotFoundCode = "VLE02";

    private static readonly string PackageClassroomIsAlreadyExistsMessage = "Package Classroom is already exists";
    private static readonly string PackageClassroomIsAlreadyExistsCode = "VPC01";

    private static readonly string PackageClassroomNotFoundMessage = "Package Classroom not found";
    private static readonly string PackageClassroomNotFoundCode = "VPC02";
    
    private static readonly string ClassroomIsAlreadyExistsMessage = "Classroom is already exists";
    private static readonly string ClassroomIsAlreadyExistsCode = "VCC01";

    private static readonly string ClassroomNotFoundMessage = "Classroom not found";
    private static readonly string ClassroomNotFoundCode = "VCC02";

    private static readonly string LessonAlreadyExistsMessage = "Lesson is already exists";
    private static readonly string LessonAlreadyExistsCode = "VL01";

    private static readonly string LessonNotFoundMessage = "Lesson not found";
    private static readonly string LessonNotFoundCode = "VL02";

    private static readonly string EducatorDayHourNotFoundMessage = "EducatorDayHour not found";
    private static readonly string EducatorDayHourNotFoundCode = "VEDH01";

    private static readonly string EducatorDayHourIsAlreadyExistsMessage = "EducatorDayHour is already exists";
    private static readonly string EducatorDayHourIsAlreadyExistsCode = "VEDH02";

    private static readonly string LessonEducatorLessonIdIsNull = "LessonEducator LessonId is null";
    private static readonly string LessonEducatorLessonIdIsNullCode = "VLE03";

    public static readonly ValidationFailure LessonEducatorLessonIdIsNullError = new()
    {
        ErrorCode = LessonEducatorLessonIdIsNullCode,
        ErrorMessage = LessonEducatorLessonIdIsNull
    };

    public static readonly ValidationFailure PersonIsAlreadyExists = new()
    {
        ErrorMessage = PersonIsAlreadyExistsMessage,
        ErrorCode = PersonIsAlreadyExistsCode
    };

    public static readonly ValidationFailure CategoryIsAlreadyExists = new()
    {
        ErrorMessage = CategoryIsAlreadyExistsMessage,
        ErrorCode = CategoryIsAlreadyExistsCode
    };

    public static readonly ValidationFailure CategoryNotFound = new()
    {
        ErrorMessage = CategoryNotFoundMessage,
        ErrorCode = CategoryNotFoundCode
    };

    public static readonly ValidationFailure SubCategoryIsAlreadyExists = new()
    {
        ErrorCode = SubCategoryIsAlreadyExistsCode,
        ErrorMessage = SubCategoryIsAlreadyExistsMessage
    };

    public static readonly ValidationFailure SubCategoryNotFound = new()
    {
        ErrorCode = SubCategoryNotFoundCode,
        ErrorMessage = SubCategoryNotFoundMessage
    };

    public static readonly ValidationFailure LessonEducatorIsAlreadyExists = new()
    {
        ErrorCode = LessonEducatorIsAlreadyExistsCode,
        ErrorMessage = LessonEducatorIsAlreadyExistsMessage
    };

    public static readonly ValidationFailure LessonEducatorNotFound = new()
    {
        ErrorCode = LessonEducatorNotFoundCode,
        ErrorMessage = LessonEducatorNotFoundMessage
    };

    public static readonly ValidationFailure PackageClassroomIsAlreadyExists = new()
    {
        ErrorCode = PackageClassroomIsAlreadyExistsCode,
        ErrorMessage = PackageClassroomIsAlreadyExistsMessage
    };

    public static readonly ValidationFailure PackageClassroomNotFound = new()
    {
        ErrorMessage = PackageClassroomNotFoundMessage,
        ErrorCode = PackageClassroomNotFoundCode
    };

    public static readonly ValidationFailure ClassroomIsAlreadyExists = new()
    {
        ErrorMessage = ClassroomIsAlreadyExistsMessage,
        ErrorCode = ClassroomIsAlreadyExistsCode
    };

    public static readonly ValidationFailure ClassroomNotFound = new()
    {
        ErrorMessage = ClassroomNotFoundMessage,
        ErrorCode = ClassroomNotFoundCode
    };

    public static readonly ValidationFailure LessonAlreadyExists = new()
    {
        ErrorMessage = LessonAlreadyExistsMessage,
        ErrorCode = LessonAlreadyExistsCode
    };

    public static readonly ValidationFailure LessonNotFound = new()
    {
        ErrorCode = LessonNotFoundCode,
        ErrorMessage = LessonNotFoundMessage
    };

    public static readonly ValidationFailure EducatorDayHourNotFound = new()
    {
        ErrorCode = EducatorDayHourNotFoundCode,
        ErrorMessage = EducatorDayHourNotFoundMessage
    };

    public static readonly ValidationFailure EducatorDayHourIsAlreadyExists = new()
    {
        ErrorCode = EducatorDayHourIsAlreadyExistsCode,
        ErrorMessage = EducatorDayHourIsAlreadyExistsMessage
    };
}

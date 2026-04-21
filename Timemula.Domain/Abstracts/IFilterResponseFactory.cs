using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;

namespace Timemula.Domain.Abstracts;

public interface IFilterResponseFactory
{
    FilterResponse BuildAvailableResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int priority,
        int classroomCapacity,
        int customerCount,
        int lessonCapacity,
        string lessonName,
        string unicKey,
        List<DayAndHours>? days = null);

    FilterResponse BuildClosedGroupResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int classroomCapacity,
        int customerCount,
        string lessonName,
        string unicKey);

    FilterResponse BuildClassFullResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int classroomCapacity,
        int customerCount,
        string lessonName,
        string unicKey);

    FilterResponse BuildLessonFullResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int lessonCapacity,
        int customerCount,
        string lessonName,
        string unicKey);

    FilterResponse BuildDifferentLessonResponse(
       long classroomId,
       string classroomName,
       TimeSlot slot,
       string conflictingLessonName,
       int classroomCapacity,
       int lessonCapacity,
       int customerCount,
       string unicKey);

    FilterResponse BuildEducatorMismatchResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        string lessonName,
        string unicKey);

    FilterResponse BuildMinimumConMismatchResponse(
         long classroomId,
         string classroomName,
         TimeSlot slot,
         int classroomCapacity,
         int customerCount,
         string lessonName,
         string unicKey);
}

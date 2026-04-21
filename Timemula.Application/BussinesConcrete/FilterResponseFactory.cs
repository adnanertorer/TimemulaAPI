using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;

namespace Timemula.Application.BussinesConcrete;

public class FilterResponseFactory : IFilterResponseFactory
{
    public FilterResponse BuildAvailableResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int priority,
        int classroomCapacity,
        int customerCount,
        int lessonCapacity,
        string lessonName,
        string unicKey,
        List<DayAndHours>? days = null)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = priority,
            ClassroomCapacity = classroomCapacity,
            CustomerCount = customerCount,
            IsClosed = false,
            LessonCapacity = lessonCapacity,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {lessonName} ({priority}. Öncelikli) Sınıf Kontenjan:{customerCount}/{classroomCapacity} Ders Kontenjan:{customerCount}/{lessonCapacity} (MÜSAİT)",
            LessonName = lessonName,
            Reason = "MÜSAİT",
            UnicKey = unicKey,
            resultDaysAndHours = days,
            IsAvailable = true
        };
    }

    public FilterResponse BuildClosedGroupResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int classroomCapacity,
        int customerCount,
        string lessonName,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = classroomCapacity,
            CustomerCount = customerCount,
            IsClosed = true,
            LessonCapacity = 0,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {lessonName}  Sınıf Kontenjan:{customerCount}/{classroomCapacity} (KAPALI GRUB VAR)",
            LessonName = lessonName,
            Reason = "KAPALI GRUB VAR",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }

    public FilterResponse BuildClassFullResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int classroomCapacity,
        int customerCount,
        string lessonName,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = classroomCapacity,
            CustomerCount = customerCount,
            IsClosed = true,
            LessonCapacity = classroomCapacity,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {lessonName}  Sınıf Kontenjan:{customerCount}/{classroomCapacity} (SINIF KONTENJANI DOLMUŞ)",
            LessonName = lessonName,
            Reason = "SINIF KONTENJANI DOLMUŞ",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }

    public FilterResponse BuildLessonFullResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        int lessonCapacity,
        int customerCount,
        string lessonName,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = lessonCapacity,
            CustomerCount = customerCount,
            IsClosed = true,
            LessonCapacity = lessonCapacity,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {lessonName} Ders Kontenjan:{customerCount}/{lessonCapacity} (DERS KONTENJANI DOLMUŞ)",
            LessonName = lessonName,
            Reason = "DERS KONTENJANI DOLMUŞ",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }

    public FilterResponse BuildDifferentLessonResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        string conflictingLessonName,
        int classroomCapacity,
        int lessonCapacity,
        int customerCount,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = classroomCapacity,
            CustomerCount = customerCount,
            IsClosed = true,
            LessonCapacity = lessonCapacity,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {conflictingLessonName}  Sınıf Kontenjan:{customerCount}/{classroomCapacity} (SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR)",
            LessonName = conflictingLessonName,
            Reason = "SINIF MÜSAİT FAKAT FARKLI BİR DERS İŞLENİYOR",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }

    public FilterResponse BuildEducatorMismatchResponse(
        long classroomId,
        string classroomName,
        TimeSlot slot,
        string lessonName,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = 0,
            CustomerCount = 0,
            IsClosed = true,
            LessonCapacity = 0,
            Description = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
            LessonName = lessonName,
            Reason = "EĞİTMEN MESAİ SAATLERİ UYUMSUZ",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }

    public FilterResponse BuildMinimumConMismatchResponse(long classroomId,
        string classroomName,
        TimeSlot slot,
        int classroomCapacity,
        int customerCount,
        string lessonName,
        string unicKey)
    {
        return new FilterResponse
        {
            ClassroomId = classroomId,
            ClassroomName = classroomName,
            LessonStart = slot.StartDate,
            LessonFinish = slot.StartDate.AddMinutes(slot.Duration),
            Priority = 0,
            ClassroomCapacity = classroomCapacity,
            CustomerCount = customerCount,
            IsClosed = true,
            LessonCapacity = 0,
            Description = $"{classroomName} - {slot.StartDate} - {slot.StartDate.AddMinutes(slot.Duration)} {lessonName}  Sınıf Kontenjan:{customerCount}/{classroomCapacity} (DERS MİNİMUM KİŞİ SAYISININ ALTINDA)",
            LessonName = lessonName,
            Reason = "DERS MİNİMUM KİŞİ SAYISININ ALTINDA",
            UnicKey = unicKey,
            IsAvailable = false
        };
    }
}

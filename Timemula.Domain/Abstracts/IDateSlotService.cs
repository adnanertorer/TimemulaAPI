using Timemula.Domain.BusinessDtos;

namespace Timemula.Domain.Abstracts;

public interface IDateSlotService
{
    List<TimeSlot> GenerateSlots(SellPackageCriteria resource, int seanceCount, int duration);
}
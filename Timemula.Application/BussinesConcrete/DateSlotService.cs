using Timemula.Domain.Abstracts;
using Timemula.Domain.BusinessDtos;

namespace Timemula.Application.BussinesConcrete;

public class DateSlotService : IDateSlotService
{
    public List<TimeSlot> GenerateSlots(SellPackageCriteria resource, int seanceCount, int duration)
    {
        var slots = new List<TimeSlot>();
        var resultDays = new List<DayAndHours>();


        var current = resource.StartTime; // original logic keeps
        bool running = true;


        while (running)
        {
            int day = (int)current.DayOfWeek;
            var matchingDay = resource.DayAndHourList.FirstOrDefault(x => x.Day == day);


            if (matchingDay != null)
            {
                if (slots.Count < seanceCount)
                {
                    var startTs = TimeSpan.Parse(matchingDay.DayStartTime);
                    var endTs = TimeSpan.Parse(matchingDay.DayFinishTime);


                    var startDate = new DateTime(
                    current.Year, current.Month, current.Day,
                    startTs.Hours, startTs.Minutes, startTs.Seconds,
                    DateTimeKind.Utc);


                    var endDate = new DateTime(
                    current.Year, current.Month, current.Day,
                    endTs.Hours, endTs.Minutes, endTs.Seconds,
                    DateTimeKind.Utc);


                    slots.Add(new TimeSlot
                    {
                        StartDate = startDate,
                        EndDate = endDate,
                        Duration = duration
                    });


                    if (!resultDays.Any(d => d.Day == day))
                    {
                        resultDays.Add(new DayAndHours
                        {
                            Day = day,
                            DayStartTime = matchingDay.DayStartTime,
                            DayFinishTime = matchingDay.DayFinishTime
                        });
                    }


                    current = current.AddDays(1);
                }
                else
                {
                    running = false;
                }
            }
            else
            {
                current = current.AddDays(1);
            }
        }


        return slots;
    }
}

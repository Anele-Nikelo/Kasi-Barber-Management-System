using Barber.Data.Models.Domains;
using Barber.Data.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barber.Data.Repositories
{
    public static class AvailabilityCalculator
    {
        // ---- Opening hours: change these to suit the shop ----
        public static readonly TimeSpan FirstSlot = TimeSpan.FromHours(8);   // 08:00
        public static readonly TimeSpan LastSlot = TimeSpan.FromHours(17);   // 17:00 (latest start time)
        public const int StepMinutes = 30;

        public static int SlotCount =>
            (int)((LastSlot - FirstSlot).TotalMinutes / StepMinutes) + 1;

        public static bool IsOpenDay(DateTime date) => date.DayOfWeek != DayOfWeek.Sunday;

        /// <summary>Current date and time in South Africa, whatever the server's time zone is.</summary>
        public static DateTime NowLocal()
        {
            foreach (var id in new[] { "Africa/Johannesburg", "South Africa Standard Time" })
            {
                try
                {
                    return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(id));
                }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return DateTime.UtcNow.AddHours(2);
        }

        public static List<SlotInfo> GetSlots(
            DateTime date,
            DateTime now,
            int durationMinutes,
            IReadOnlyCollection<int> barberIds,
            IReadOnlyCollection<BookedSlot> bookedForDate)
        {
            var needed = Math.Max(1, (int)Math.Ceiling(durationMinutes / (double)StepMinutes));

            // Which 30-minute cells each barber is already busy in
            var busy = new Dictionary<int, HashSet<int>>();
            foreach (var id in barberIds) busy[id] = new HashSet<int>();

            foreach (var b in bookedForDate)
            {
                if (!busy.TryGetValue(b.BarberID, out var cells)) continue;

                var start = (int)Math.Floor((b.StartTime - FirstSlot).TotalMinutes / StepMinutes);
                var count = Math.Max(1, (int)Math.Ceiling(b.DurationMinutes / (double)StepMinutes));
                for (var k = 0; k < count; k++) cells.Add(start + k);
            }

            var dayIsBookable = IsOpenDay(date) && date.Date >= now.Date;
            var slots = new List<SlotInfo>();

            for (var i = 0; i < SlotCount; i++)
            {
                var time = FirstSlot + TimeSpan.FromMinutes(i * StepMinutes);
                var available = false;

                var alreadyPassed = date.Date == now.Date && time <= now.TimeOfDay;

                if (dayIsBookable && !alreadyPassed)
                {
                    foreach (var id in barberIds)
                    {
                        var free = true;
                        for (var k = 0; k < needed; k++)
                        {
                            if (busy[id].Contains(i + k)) { free = false; break; }
                        }
                        if (free) { available = true; break; }
                    }
                }

                slots.Add(new SlotInfo { Time = time.ToString(@"hh\:mm"), Available = available });
            }

            return slots;
        }

        public static List<DayAvailability> GetMonth(
            DateTime firstOfMonth,
            DateTime now,
            int durationMinutes,
            IReadOnlyCollection<int> barberIds,
            IEnumerable<BookedSlot> booked)
        {
            var byDate = booked
                .GroupBy(b => b.AppointmentDate.Date)
                .ToDictionary(g => g.Key, g => (IReadOnlyCollection<BookedSlot>)g.ToList());

            var result = new List<DayAvailability>();
            var days = DateTime.DaysInMonth(firstOfMonth.Year, firstOfMonth.Month);

            for (var d = 1; d <= days; d++)
            {
                var date = new DateTime(firstOfMonth.Year, firstOfMonth.Month, d);
                byDate.TryGetValue(date, out var forDate);

                var slots = GetSlots(date, now, durationMinutes, barberIds,
                                     forDate ?? new List<BookedSlot>());

                result.Add(new DayAvailability
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    Available = slots.Count(s => s.Available),
                    Total = SlotCount,
                    Closed = !IsOpenDay(date)
                });
            }

            return result;
        }
    }
}

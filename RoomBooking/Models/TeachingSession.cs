using System;
using System.Collections.Generic;

namespace RoomBooking.Models
{
    // One teaching session. When it is booked, RoomId says which room it is in,
    // so the saved bookings are just a list of TeachingSession objects.
    public class TeachingSession
    {
        public string ModuleName { get; set; }
        public int NumberOfStudents { get; set; }
        public List<string> RequiredEquipment { get; set; } = new List<string>();
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string RoomId { get; set; } = "";

        // checks that the data of the session makes sense
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(ModuleName))
            {
                return false;
            }
            if (NumberOfStudents <= 0)
            {
                return false;
            }
            if (RequiredEquipment == null)
            {
                return false;
            }
            // the end time must be after the start time
            if (EndTime <= StartTime)
            {
                return false;
            }
            return true;
        }

        // true if the two sessions are on the same day and their times cross each other
        public bool OverlapsWith(TeachingSession other)
        {
            if (Date.Date != other.Date.Date)
            {
                return false;
            }
            return StartTime <= other.EndTime && other.StartTime <= EndTime;
        }

        public override string ToString()
        {
            return ModuleName + " | " + NumberOfStudents + " students | " +
                   Date.ToString("yyyy-MM-dd") + " " + StartTime.ToString(@"hh\:mm") + "-" + EndTime.ToString(@"hh\:mm");
        }
    }
}

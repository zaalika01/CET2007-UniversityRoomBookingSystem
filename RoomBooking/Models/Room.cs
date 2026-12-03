using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RoomBooking.Models
{
    // Base class for all rooms. It is abstract, so only the three room types can be created.
    // The three attribute lines tell System.Text.Json which room class to make when it reads
    // the "type" field of rooms.json (and to write that field when saving).
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(StandardRoom), "StandardRoom")]
    [JsonDerivedType(typeof(ComputerLab), "ComputerLab")]
    [JsonDerivedType(typeof(LectureTheatre), "LectureTheatre")]
    public abstract class Room
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<string> Equipment { get; set; } = new List<string>();

        // each child class gives its own type name
        [JsonIgnore]
        public abstract string RoomType { get; }

        // checks that the room data is correct (child classes add their own rules)
        public virtual bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name))
            {
                return false;
            }
            if (Capacity <= 0)
            {
                return false;
            }
            if (Equipment == null)
            {
                return false;
            }
            return true;
        }

        // returns a list of reasons why the room does NOT fit the session (empty list = it fits)
        public virtual List<string> CheckSuitability(TeachingSession session)
        {
            List<string> problems = new List<string>();

            if (session.NumberOfStudents > Capacity)
            {
                problems.Add("capacity too small (room holds " + Capacity + ", session has " + session.NumberOfStudents + " students)");
            }

            foreach (string needed in session.RequiredEquipment)
            {
                if (!HasEquipment(needed))
                {
                    problems.Add("missing equipment: " + needed);
                }
            }

            return problems;
        }

        // linear search through the equipment list (ignores capital letters)
        public bool HasEquipment(string item)
        {
            foreach (string have in Equipment)
            {
                if (string.Equals(have, item, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // extra text for the room list, child classes can add more
        public virtual string GetDetails()
        {
            return "";
        }

        public override string ToString()
        {
            string text = Id.PadRight(6) + Name.PadRight(26) + RoomType.PadRight(17) + Capacity.ToString().PadLeft(4) + "  " + string.Join(", ", Equipment);
            string extra = GetDetails();
            if (extra != "")
            {
                text += "  [" + extra + "]";
            }
            return text;
        }
    }
}

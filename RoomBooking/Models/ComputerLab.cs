using System.Collections.Generic;
 
namespace RoomBooking.Models
{
    // A computer lab: it also needs enough workstations for the students.
    public class ComputerLab : Room
    {
        public int Workstations { get; set; }

        public override string RoomType
        {
            get { return "Computer Lab"; }
        }

        public override bool IsValid()
        {
            return base.IsValid() && Workstations > 0 && Workstations <= Capacity;
        }

        // polymorphism: same method name as in Room, but with one more check
        public override List<string> CheckSuitability(TeachingSession session)
        {
            List<string> problems = base.CheckSuitability(session);

            if (session.NumberOfStudents > Workstations)
            {
                problems.Add("not enough workstations (lab has " + Workstations + ", session has " + session.NumberOfStudents + " students)");
            }

            return problems;
        }

        public override string GetDetails()
        {
            return Workstations + " workstations";
        }
    }
}

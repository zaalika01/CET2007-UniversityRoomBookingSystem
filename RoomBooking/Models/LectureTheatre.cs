namespace RoomBooking.Models
{
    // A lecture theatre: it has a larger capacity than the other rooms.
    public class LectureTheatre : Room
    {
        // a lecture theatre must hold at least this many people
        public const int MinimumCapacity = 100;

        public override string RoomType
        {
            get { return "Lecture Theatre"; }
        }

        public override bool IsValid()
        {
            return base.IsValid() && Capacity >= MinimumCapacity;
        }

        public override string GetDetails()
        {
            return "large capacity";
        }
    }
}

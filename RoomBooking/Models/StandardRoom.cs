namespace RoomBooking.Models
{
    // A normal teaching room. It only uses the basic checks of Room.
    public class StandardRoom : Room
    {
        public override string RoomType
        {
            get { return "Standard Room"; }
        }
    }
}

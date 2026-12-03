using RoomBooking.Menu;

namespace RoomBooking
{
    // Program.cs is kept small: all the work is done in MenuApp.
    public class Program
    {
        public static void Main(string[] args)
        {
            MenuApp app = new MenuApp();
            app.Run();
        }
    }
}

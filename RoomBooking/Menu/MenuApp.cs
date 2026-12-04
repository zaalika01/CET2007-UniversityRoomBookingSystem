using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RoomBooking.Exceptions;
using RoomBooking.Logging;
using RoomBooking.Models;
using RoomBooking.Services;
using RoomBooking.Storage;
 
namespace RoomBooking.Menu
{
    // The console menu. It reads what the user types, checks it and prints the results.
    public class MenuApp
    {
        private BookingService service;
        private Logger logger = Logger.Instance;

        public MenuApp()
        {
            // the data files are in the Data folder next to the .exe
            string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
            logger.SetLogPath(Path.Combine(dataFolder, "booking_log.txt"));

            IRepository<Room> roomRepository = new JsonRepository<Room>(Path.Combine(dataFolder, "rooms.json"));
            IRepository<TeachingSession> bookingRepository = new JsonRepository<TeachingSession>(Path.Combine(dataFolder, "bookings.json"));
            service = new BookingService(roomRepository, bookingRepository);
        }

        public void Run()
        {
            Console.WriteLine("=== University Room Booking System ===");
            logger.Log("Program started");
            LoadData();

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = ReadInt("Choose an option (1-7): ", 1, 7);

                if (choice == 1)
                {
                    ViewRooms();
                }
                else if (choice == 2)
                {
                    CheckSuitability();
                }
                else if (choice == 3)
                {
                    CreateBooking();
                }
                else if (choice == 4)
                {
                    SearchRooms();
                }
                else if (choice == 5)
                {
                    SortRooms();
                }
                else if (choice == 6)
                {
                    ViewBookings();
                }
                else
                {
                    running = false;
                }
            }

            logger.Log("Program closed");
            Console.WriteLine("Goodbye.");
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1. View rooms");
            Console.WriteLine("2. Check room suitability");
            Console.WriteLine("3. Create a booking");
            Console.WriteLine("4. Search rooms");
            Console.WriteLine("5. Sort rooms");
            Console.WriteLine("6. View bookings");
            Console.WriteLine("7. Exit");
        }

        // loads both JSON files when the program starts and shows file problems
        private void LoadData()
        {
            try
            {
                int count = service.LoadRooms();
                Console.WriteLine("Rooms loaded: " + count + " (skipped " + service.SkippedRooms + " invalid records)");
            }
            catch (BookingException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("The program continues with no rooms.");
            }

            try
            {
                int count = service.LoadBookings();
                Console.WriteLine("Bookings loaded: " + count + " (skipped " + service.SkippedBookings + " invalid records)");
            }
            catch (BookingException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("The program continues with no bookings.");
            }
        }

        // option 1
        private void ViewRooms()
        {
            Console.WriteLine();
            if (service.Rooms.Count == 0)
            {
                Console.WriteLine("There are no rooms to show.");
                return;
            }
            PrintRooms(service.Rooms);
        }

        // option 2: shows which rooms fit a teaching session and why the others do not
        private void CheckSuitability()
        {
            if (service.Rooms.Count == 0)
            {
                Console.WriteLine("There are no rooms to check.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Enter the teaching session:");
            TeachingSession session = ReadSession();
            Dictionary<string, List<string>> results = service.CheckAllRooms(session);

            Console.WriteLine();
            foreach (Room room in service.Rooms)
            {
                List<string> problems = results[room.Id];
                if (problems.Count == 0)
                {
                    Console.WriteLine(room.Id.PadRight(6) + room.Name.PadRight(26) + "SUITABLE");
                }
                else
                {
                    Console.WriteLine(room.Id.PadRight(6) + room.Name.PadRight(26) + "NOT suitable: " + string.Join("; ", problems));
                }
            }
        }

        // option 3
        private void CreateBooking()
        {
            if (service.Rooms.Count == 0)
            {
                Console.WriteLine("There are no rooms, so nothing can be booked.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Enter the teaching session:");
            TeachingSession session = ReadSession();
            string roomId = ReadText("Room ID to book: ");

            try
            {
                service.CreateBooking(roomId, session);
                Console.WriteLine("Booking created: " + session.ToString() + " in room " + session.RoomId);
            }
            catch (BookingException ex)
            {
                Console.WriteLine("Booking NOT created. " + ex.Message);
            }
        }

        // option 4
        private void SearchRooms()
        {
            Console.WriteLine();
            Console.WriteLine("1. Search by room ID");
            Console.WriteLine("2. Search by room name");
            int choice = ReadInt("Choose (1-2): ", 1, 2);

            List<Room> results;
            if (choice == 1)
            {
                results = service.SearchById(ReadText("Room ID: "));
            }
            else
            {
                results = service.SearchByName(ReadText("Part of the room name: "));
            }

            Console.WriteLine();
            if (results.Count == 0)
            {
                Console.WriteLine("No rooms found.");
            }
            else
            {
                PrintRooms(results);
            }
        }

        // option 5
        private void SortRooms()
        {
            Console.WriteLine();
            Console.WriteLine("1. Capacity (smallest first)");
            Console.WriteLine("2. Capacity (largest first)");
            Console.WriteLine("3. Name (A-Z)");
            Console.WriteLine("4. Room ID");
            int choice = ReadInt("Sort by (1-4): ", 1, 4);

            List<Room> sorted;
            if (choice == 1)
            {
                sorted = service.SortRooms("capacity", true);
            }
            else if (choice == 2)
            {
                sorted = service.SortRooms("capacity", false);
            }
            else if (choice == 3)
            {
                sorted = service.SortRooms("name", true);
            }
            else
            {
                sorted = service.SortRooms("id", true);
            }

            Console.WriteLine();
            PrintRooms(sorted);
        }

        // option 6
        private void ViewBookings()
        {
            Console.WriteLine();
            if (service.Bookings.Count == 0)
            {
                Console.WriteLine("There are no bookings yet.");
                return;
            }

            foreach (TeachingSession booking in service.Bookings)
            {
                Room room = service.FindRoomById(booking.RoomId);
                string roomName = room == null ? "unknown room" : room.Name;
                Console.WriteLine(booking.RoomId.PadRight(6) + roomName.PadRight(26) + booking.ToString() + "  [" + string.Join(", ", booking.RequiredEquipment) + "]");
            }
        }

        private void PrintRooms(List<Room> list)
        {
            Console.WriteLine("ID    Name                      Type              Cap  Equipment");
            foreach (Room room in list)
            {
                Console.WriteLine(room.ToString());
            }
        }

        // ---------- reading and checking user input ----------

        // asks for the 6 parts of a teaching session
        private TeachingSession ReadSession()
        {
            TeachingSession session = new TeachingSession();
            session.ModuleName = ReadText("Module name: ");
            session.NumberOfStudents = ReadInt("Number of students: ", 1, 1000);
            session.RequiredEquipment = ReadEquipment();
            session.Date = ReadDate("Date (yyyy-MM-dd): ");

            // keep asking until the end time is after the start time
            while (true)
            {
                session.StartTime = ReadTime("Start time (HH:mm): ");
                session.EndTime = ReadTime("End time (HH:mm): ");
                if (session.EndTime > session.StartTime)
                {
                    break;
                }
                Console.WriteLine("The end time must be after the start time.");
            }
            return session;
        }

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
                Console.WriteLine("Please type something.");
            }
        }

        private int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                int number;
                if (int.TryParse(text, out number) && number >= min && number <= max)
                {
                    return number;
                }
                Console.WriteLine("Invalid input. Please enter a whole number from " + min + " to " + max + ".");
            }
        }

        private DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                DateTime date;
                if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return date;
                }
                Console.WriteLine("Invalid date. Use the format yyyy-MM-dd, for example 2026-12-07.");
            }
        }

        private TimeSpan ReadTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();
                DateTime time;
                if (DateTime.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
                {
                    return time.TimeOfDay;
                }
                Console.WriteLine("Invalid time. Use the 24-hour format HH:mm, for example 09:30.");
            }
        }

        // equipment is typed as a comma separated list, an empty line means "no equipment"
        private List<string> ReadEquipment()
        {
            Console.Write("Required equipment (comma separated, or press Enter for none): ");
            string text = Console.ReadLine();
            List<string> equipment = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return equipment;
            }

            string[] parts = text.Split(',');
            foreach (string part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    equipment.Add(part.Trim());
                }
            }
            return equipment;
        }
    }
}

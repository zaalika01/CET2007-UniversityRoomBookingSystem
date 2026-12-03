using System;
using System.Collections.Generic;
using System.IO;
using RoomBooking.Logging;
using RoomBooking.Models;
using RoomBooking.Services;

namespace RoomBooking.Tests
{
    // Small helper methods so the test classes stay short.
    public static class TestHelper
    {
        // five rooms of all three types
        public static List<Room> MakeRooms()
        {
            List<Room> rooms = new List<Room>();
            rooms.Add(new StandardRoom { Id = "S101", Name = "Seminar Room A", Capacity = 30, Equipment = new List<string> { "Projector", "Whiteboard" } });
            rooms.Add(new ComputerLab { Id = "CL1", Name = "Computer Lab 1", Capacity = 30, Workstations = 30, Equipment = new List<string> { "Computers", "Projector" } });
            rooms.Add(new ComputerLab { Id = "CL3", Name = "Computer Lab 3", Capacity = 40, Workstations = 36, Equipment = new List<string> { "Computers", "Projector" } });
            rooms.Add(new LectureTheatre { Id = "LT1", Name = "Main Lecture Theatre", Capacity = 200, Equipment = new List<string> { "Projector", "Microphone" } });
            rooms.Add(new LectureTheatre { Id = "LT2", Name = "Science Lecture Theatre", Capacity = 120, Equipment = new List<string> { "Projector" } });
            return rooms;
        }

        public static TeachingSession MakeSession(string module, int students, string[] equipment, string date, string start, string end)
        {
            TeachingSession session = new TeachingSession();
            session.ModuleName = module;
            session.NumberOfStudents = students;
            session.RequiredEquipment = new List<string>(equipment);
            session.Date = DateTime.Parse(date);
            session.StartTime = TimeSpan.Parse(start);
            session.EndTime = TimeSpan.Parse(end);
            return session;
        }

        // points the Logger to a new temp file and returns the path
        public static string UseTempLog()
        {
            string path = Path.Combine(Path.GetTempPath(), "roombooking_test_" + Guid.NewGuid().ToString("N") + ".txt");
            Logger.Instance.SetLogPath(path);
            return path;
        }

        // makes a service that uses two fake repositories filled with the rooms
        public static BookingService MakeService(out FakeRepository<Room> roomRepo, out FakeRepository<TeachingSession> bookingRepo)
        {
            roomRepo = new FakeRepository<Room>();
            roomRepo.Items = MakeRooms();
            bookingRepo = new FakeRepository<TeachingSession>();

            BookingService service = new BookingService(roomRepo, bookingRepo);
            service.LoadRooms();
            service.LoadBookings();
            return service;
        }
    }
}

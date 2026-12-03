using System;
using System.Collections.Generic;
using System.IO;
using RoomBooking.Exceptions;
using RoomBooking.Models;
using RoomBooking.Services;
using RoomBooking.Storage;

namespace RoomBooking.Tests
{
    // INTEGRATION TESTS with REAL files: BookingService + JsonRepository + the JSON files in a temp folder.
    [TestClass]
    public class JsonPersistenceIntegrationTests
    {
        private string folder;
        private string roomsFile;
        private string bookingsFile;

        [TestInitialize]
        public void Setup()
        {
            TestHelper.UseTempLog();
            folder = Path.Combine(Path.GetTempPath(), "roombooking_json_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            roomsFile = Path.Combine(folder, "rooms.json");
            bookingsFile = Path.Combine(folder, "bookings.json");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        private BookingService MakeService()
        {
            return new BookingService(new JsonRepository<Room>(roomsFile), new JsonRepository<TeachingSession>(bookingsFile));
        }

        [TestMethod]
        public void RoomsSavedToJson_AreLoadedAsTheCorrectRoomTypes()
        {
            new JsonRepository<Room>(roomsFile).SaveAll(TestHelper.MakeRooms());
            BookingService service = MakeService();

            int count = service.LoadRooms();

            Assert.AreEqual(5, count);
            Assert.IsInstanceOfType<StandardRoom>(service.FindRoomById("S101"));
            Assert.IsInstanceOfType<LectureTheatre>(service.FindRoomById("LT1"));
            ComputerLab lab = Assert.IsInstanceOfType<ComputerLab>(service.FindRoomById("CL3"));
            Assert.AreEqual(36, lab.Workstations);
        }

        [TestMethod]
        public void BookingCreatedInOneService_IsLoadedByANewService()
        {
            new JsonRepository<Room>(roomsFile).SaveAll(TestHelper.MakeRooms());
            BookingService first = MakeService();
            first.LoadRooms();
            first.CreateBooking("LT1", TestHelper.MakeSession("Software Engineering", 150, new[] { "Projector", "Microphone" }, "2026-12-07", "10:00", "12:00"));

            // a second service reads the file that the first one wrote
            BookingService second = MakeService();
            second.LoadRooms();
            second.LoadBookings();

            Assert.HasCount(1, second.Bookings);
            Assert.AreEqual("Software Engineering", second.Bookings[0].ModuleName);
            Assert.AreEqual("LT1", second.Bookings[0].RoomId);
            Assert.AreEqual(TimeSpan.FromHours(10), second.Bookings[0].StartTime);
            Assert.AreEqual(new DateTime(2026, 12, 7), second.Bookings[0].Date);
        }

        [TestMethod]
        public void LoadRooms_MissingFile_ThrowsBookingException()
        {
            BookingService service = MakeService();

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.LoadRooms());

            Assert.Contains("was not found", ex.Message);
        }

        [TestMethod]
        public void LoadRooms_MalformedJson_ThrowsBookingException()
        {
            File.WriteAllText(roomsFile, "[ { \"type\": \"StandardRoom\", \"Id\": \"S101\", ");
            BookingService service = MakeService();

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.LoadRooms());

            Assert.Contains("malformed", ex.Message);
        }

        [TestMethod]
        public void LoadRooms_InvalidRecords_AreSkipped()
        {
            string json = """
            [
              { "type": "StandardRoom", "Id": "S101", "Name": "Seminar Room A", "Capacity": 30, "Equipment": [] },
              { "type": "StandardRoom", "Id": "S900", "Name": "Broken Room", "Capacity": -5, "Equipment": [] },
              { "type": "LectureTheatre", "Id": "LT9", "Name": "Small Theatre", "Capacity": 50, "Equipment": [] },
              { "type": "ComputerLab", "Id": "CL9", "Name": "Empty Lab", "Capacity": 20, "Equipment": [], "Workstations": 0 },
              { "type": "StandardRoom", "Id": "S101", "Name": "Same ID again", "Capacity": 25, "Equipment": [] }
            ]
            """;
            File.WriteAllText(roomsFile, json);
            BookingService service = MakeService();

            int count = service.LoadRooms();

            Assert.AreEqual(1, count);
            Assert.AreEqual(4, service.SkippedRooms);
        }

        [TestMethod]
        public void LoadBookings_RecordWithoutRoomOrTimes_IsSkipped()
        {
            string json = """
            [
              { "ModuleName": "Good", "NumberOfStudents": 10, "RequiredEquipment": [], "Date": "2026-12-07T00:00:00", "StartTime": "09:00:00", "EndTime": "10:00:00", "RoomId": "S101" },
              { "ModuleName": "No room", "NumberOfStudents": 10, "RequiredEquipment": [], "Date": "2026-12-07T00:00:00", "StartTime": "09:00:00", "EndTime": "10:00:00", "RoomId": "" },
              { "ModuleName": "Bad times", "NumberOfStudents": 10, "RequiredEquipment": [], "Date": "2026-12-07T00:00:00", "StartTime": "11:00:00", "EndTime": "10:00:00", "RoomId": "S101" }
            ]
            """;
            File.WriteAllText(bookingsFile, json);
            BookingService service = MakeService();

            int count = service.LoadBookings();

            Assert.AreEqual(1, count);
            Assert.AreEqual(2, service.SkippedBookings);
        }
    }
}

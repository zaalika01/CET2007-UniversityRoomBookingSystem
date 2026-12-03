using System.IO;
using RoomBooking.Exceptions;
using RoomBooking.Logging;
using RoomBooking.Models;
using RoomBooking.Services;

namespace RoomBooking.Tests
{
    // INTEGRATION TESTS for the text log: a real booking action must leave a line in the TXT file.
    [TestClass]
    public class LoggerIntegrationTests
    {
        [TestMethod]
        public void Logger_Instance_AlwaysReturnsTheSameObject()
        {
            Logger one = Logger.Instance;
            Logger two = Logger.Instance;

            Assert.AreSame(one, two);
        }

        [TestMethod]
        public void BookingActivity_IsWrittenToTheTextLog()
        {
            string logPath = TestHelper.UseTempLog();
            FakeRepository<Room> roomRepo;
            FakeRepository<TeachingSession> bookingRepo;
            BookingService service = TestHelper.MakeService(out roomRepo, out bookingRepo);

            service.CreateBooking("S101", TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "10:00"));
            Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", TestHelper.MakeSession("Networks", 20, new string[0], "2026-12-07", "09:30", "10:30")));

            string log = File.ReadAllText(logPath);
            Assert.Contains("Booking CREATED", log);
            Assert.Contains("Booking REJECTED", log);
            Assert.Contains("Loaded 5 rooms", log);
        }
    }
}

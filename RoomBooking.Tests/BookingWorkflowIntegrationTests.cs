using System.Collections.Generic;
using RoomBooking.Exceptions;
using RoomBooking.Models;
using RoomBooking.Services;

namespace RoomBooking.Tests
{
    // INTEGRATION TESTS: the whole booking workflow is tested with the real BookingService,
    // the real room classes and TeachingSession, the real Logger and a FAKE repository.
    // Every test has the three parts Arrange, Act, Assert.
    [TestClass]
    public class BookingWorkflowIntegrationTests
    {
        private BookingService service;
        private FakeRepository<Room> roomRepo;
        private FakeRepository<TeachingSession> bookingRepo;

        [TestInitialize]
        public void Setup()
        {
            TestHelper.UseTempLog();
            service = TestHelper.MakeService(out roomRepo, out bookingRepo);
        }

        [TestMethod]
        public void CreateBooking_SuitableRoom_IsAddedAndSaved()
        {
            // Arrange
            TeachingSession session = TestHelper.MakeSession("Programming 1", 25, new[] { "Computers" }, "2026-12-07", "09:00", "11:00");

            // Act
            service.CreateBooking("CL1", session);

            // Assert: the booking is in the service AND was sent to the repository
            Assert.HasCount(1, service.Bookings);
            Assert.AreEqual("CL1", service.Bookings[0].RoomId);
            Assert.AreEqual(1, bookingRepo.SaveCount);
            Assert.HasCount(1, bookingRepo.Items);
        }

        [TestMethod]
        public void CreateBooking_TooManyStudents_IsRejectedAndNotSaved()
        {
            TeachingSession session = TestHelper.MakeSession("Big Class", 45, new string[0], "2026-12-07", "09:00", "10:00");

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", session));

            Assert.Contains("capacity too small", ex.Message);
            Assert.HasCount(0, service.Bookings);
            Assert.AreEqual(0, bookingRepo.SaveCount);
        }

        [TestMethod]
        public void CreateBooking_MissingEquipment_IsRejected()
        {
            TeachingSession session = TestHelper.MakeSession("Recorded Lecture", 20, new[] { "Recording System" }, "2026-12-07", "09:00", "10:00");

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", session));

            Assert.Contains("missing equipment: Recording System", ex.Message);
            Assert.HasCount(0, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_LabWithTooFewWorkstations_IsRejected()
        {
            // CL3 holds 40 people but has only 36 workstations
            TeachingSession session = TestHelper.MakeSession("Web Development", 38, new[] { "Computers" }, "2026-12-07", "09:00", "10:00");

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("CL3", session));

            Assert.Contains("not enough workstations", ex.Message);
        }

        [TestMethod]
        public void CreateBooking_OverlappingTime_IsRejected()
        {
            service.CreateBooking("S101", TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "11:00"));
            TeachingSession second = TestHelper.MakeSession("Networks", 20, new string[0], "2026-12-07", "10:00", "12:00");

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", second));

            Assert.Contains("already booked by Databases", ex.Message);
            Assert.HasCount(1, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_BackToBackSessions_BothAccepted()
        {
            // the first session ends at 10:00 and the second one starts at 10:00, they do not overlap
            TeachingSession first = TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "10:00");
            TeachingSession second = TestHelper.MakeSession("Networks", 20, new string[0], "2026-12-07", "10:00", "11:00");

            service.CreateBooking("S101", first);
            service.CreateBooking("S101", second);

            Assert.HasCount(2, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_SameTimeInDifferentRoom_IsAccepted()
        {
            service.CreateBooking("S101", TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "11:00"));

            service.CreateBooking("LT1", TestHelper.MakeSession("Networks", 20, new string[0], "2026-12-07", "09:00", "11:00"));

            Assert.HasCount(2, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_SameTimeOnDifferentDay_IsAccepted()
        {
            service.CreateBooking("S101", TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "11:00"));

            service.CreateBooking("S101", TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-08", "09:00", "11:00"));

            Assert.HasCount(2, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_UnknownRoom_ThrowsBookingException()
        {
            TeachingSession session = TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "10:00");

            BookingException ex = Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("X999", session));

            Assert.Contains("does not exist", ex.Message);
        }

        [TestMethod]
        public void CreateBooking_EndBeforeStart_ThrowsBookingException()
        {
            TeachingSession session = TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "11:00", "10:00");

            Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", session));

            Assert.HasCount(0, service.Bookings);
        }

        [TestMethod]
        public void CreateBooking_SaveFails_BookingIsTakenBack()
        {
            // the repository pretends that the file cannot be written
            bookingRepo.FailOnSave = true;
            TeachingSession session = TestHelper.MakeSession("Databases", 20, new string[0], "2026-12-07", "09:00", "10:00");

            Assert.ThrowsExactly<BookingException>(() => service.CreateBooking("S101", session));

            Assert.HasCount(0, service.Bookings);
            Assert.AreEqual("", session.RoomId);
        }

        [TestMethod]
        public void CheckAllRooms_LargeSession_OnlyLectureTheatresAreSuitable()
        {
            TeachingSession session = TestHelper.MakeSession("Big Lecture", 110, new[] { "Projector" }, "2026-12-07", "09:00", "10:00");

            Dictionary<string, List<string>> results = service.CheckAllRooms(session);

            Assert.HasCount(5, results);
            Assert.HasCount(0, results["LT1"]);
            Assert.HasCount(0, results["LT2"]);
            Assert.IsGreaterThan(0, results["S101"].Count);
            Assert.IsGreaterThan(0, results["CL3"].Count);
        }
    }
}

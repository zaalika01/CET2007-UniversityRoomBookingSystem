using System.Collections.Generic;
using RoomBooking.Models;
using RoomBooking.Services;

namespace RoomBooking.Tests
{
    // INTEGRATION TESTS for the search and sort algorithms.
    // BookingService loads the rooms through a fake repository and then the algorithms run on these rooms.
    [TestClass]
    public class RoomSearchSortIntegrationTests
    {
        private BookingService service;

        [TestInitialize]
        public void Setup()
        {
            TestHelper.UseTempLog();
            FakeRepository<Room> roomRepo;
            FakeRepository<TeachingSession> bookingRepo;
            service = TestHelper.MakeService(out roomRepo, out bookingRepo);
        }

        [TestMethod]
        public void SortRooms_ByCapacityAscending_SmallestFirst()
        {
            List<Room> sorted = service.SortRooms("capacity", true);

            Assert.AreEqual("S101", sorted[0].Id);   // 30, first of the two rooms with 30
            Assert.AreEqual("CL1", sorted[1].Id);    // 30
            Assert.AreEqual("CL3", sorted[2].Id);    // 40
            Assert.AreEqual("LT2", sorted[3].Id);    // 120
            Assert.AreEqual("LT1", sorted[4].Id);    // 200
        }

        [TestMethod]
        public void SortRooms_ByCapacityDescending_LargestFirst()
        {
            List<Room> sorted = service.SortRooms("capacity", false);

            Assert.AreEqual("LT1", sorted[0].Id);
            Assert.AreEqual("LT2", sorted[1].Id);
            Assert.AreEqual("CL3", sorted[2].Id);
        }

        [TestMethod]
        public void SortRooms_ByName_IsInAlphabeticalOrder()
        {
            List<Room> sorted = service.SortRooms("name", true);

            Assert.AreEqual("Computer Lab 1", sorted[0].Name);
            Assert.AreEqual("Computer Lab 3", sorted[1].Name);
            Assert.AreEqual("Main Lecture Theatre", sorted[2].Name);
            Assert.AreEqual("Science Lecture Theatre", sorted[3].Name);
            Assert.AreEqual("Seminar Room A", sorted[4].Name);
        }

        [TestMethod]
        public void SortRooms_DoesNotChangeTheOriginalList()
        {
            service.SortRooms("capacity", false);

            Assert.AreEqual("S101", service.Rooms[0].Id);
            Assert.AreEqual("LT2", service.Rooms[4].Id);
        }

        [TestMethod]
        public void SearchById_IgnoresCapitalLetters_FindsTheRoom()
        {
            List<Room> results = service.SearchById("cl3");

            Assert.HasCount(1, results);
            Assert.AreEqual("Computer Lab 3", results[0].Name);
        }

        [TestMethod]
        public void SearchById_UnknownId_ReturnsEmptyList()
        {
            List<Room> results = service.SearchById("Z999");

            Assert.HasCount(0, results);
        }

        [TestMethod]
        public void SearchByName_PartOfName_FindsAllMatchingRooms()
        {
            List<Room> results = service.SearchByName("lecture");

            Assert.HasCount(2, results);
            Assert.AreEqual("LT1", results[0].Id);
            Assert.AreEqual("LT2", results[1].Id);
        }
    }
}

using System.Collections.Generic;
using RoomBooking.Exceptions;
using RoomBooking.Storage;

namespace RoomBooking.Tests
{
    // A FAKE repository for the integration tests. It keeps the list in memory
    // instead of a JSON file, so the tests are fast and need no files.
    // It also counts the saves and can pretend that loading or saving fails.
    public class FakeRepository<T> : IRepository<T>
    {
        public List<T> Items = new List<T>();
        public int SaveCount = 0;
        public bool FailOnSave = false;
        public bool FailOnLoad = false;

        public List<T> LoadAll()
        {
            if (FailOnLoad)
            {
                throw new BookingException("Fake load error.");
            }
            return new List<T>(Items);
        }

        public void SaveAll(List<T> items)
        {
            if (FailOnSave)
            {
                throw new BookingException("Fake save error.");
            }
            Items = new List<T>(items);
            SaveCount++;
        }
    }
}

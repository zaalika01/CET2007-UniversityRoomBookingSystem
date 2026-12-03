using System.Collections.Generic;

namespace RoomBooking.Storage
{
    // An interface for loading and saving a list of any type T.
    // BookingService only knows this interface, so a fake repository can be used in the tests.
    public interface IRepository<T>
    {
        List<T> LoadAll();
        void SaveAll(List<T> items);
    }
}

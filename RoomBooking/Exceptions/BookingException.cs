using System;
 
namespace RoomBooking.Exceptions
{
    // My own exception class. I throw it when a booking is not allowed
    // or when a room/booking file is missing or has bad data.
    public class BookingException : Exception
    {
        public BookingException(string message) : base(message)
        {
        }
 
        public BookingException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}

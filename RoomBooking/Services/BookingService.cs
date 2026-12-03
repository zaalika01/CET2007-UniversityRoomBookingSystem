using System;
using System.Collections.Generic;
using RoomBooking.Exceptions;
using RoomBooking.Logging;
using RoomBooking.Models;
using RoomBooking.Storage;

namespace RoomBooking.Services
{
    // Holds the rooms and the bookings and does all the work of the system.
    // MenuApp only asks questions and prints, this class makes the decisions.
    public class BookingService
    {
        private List<Room> rooms = new List<Room>();
        private List<TeachingSession> bookings = new List<TeachingSession>();
        private IRepository<Room> roomRepository;
        private IRepository<TeachingSession> bookingRepository;
        private Logger logger = Logger.Instance;

        private int skippedRooms;
        private int skippedBookings;

        public BookingService(IRepository<Room> roomRepository, IRepository<TeachingSession> bookingRepository)
        {
            this.roomRepository = roomRepository;
            this.bookingRepository = bookingRepository;
        }

        public List<Room> Rooms
        {
            get { return rooms; }
        }

        public List<TeachingSession> Bookings
        {
            get { return bookings; }
        }

        public int SkippedRooms
        {
            get { return skippedRooms; }
        }

        public int SkippedBookings
        {
            get { return skippedBookings; }
        }

        // loads the rooms; wrong records are skipped, file problems throw a BookingException
        public int LoadRooms()
        {
            List<Room> loaded;
            try
            {
                loaded = roomRepository.LoadAll();
            }
            catch (BookingException ex)
            {
                logger.Log("ERROR loading rooms: " + ex.Message);
                throw;
            }

            rooms = new List<Room>();
            skippedRooms = 0;

            foreach (Room room in loaded)
            {
                // skip empty records, invalid rooms and rooms with an ID that is already used
                if (room == null || !room.IsValid() || FindRoomById(room.Id) != null)
                {
                    skippedRooms++;
                    continue;
                }
                rooms.Add(room);
            }

            logger.Log("Loaded " + rooms.Count + " rooms (" + skippedRooms + " invalid records skipped)");
            return rooms.Count;
        }

        // loads the existing bookings in the same way
        public int LoadBookings()
        {
            List<TeachingSession> loaded;
            try
            {
                loaded = bookingRepository.LoadAll();
            }
            catch (BookingException ex)
            {
                logger.Log("ERROR loading bookings: " + ex.Message);
                throw;
            }

            bookings = new List<TeachingSession>();
            skippedBookings = 0;

            foreach (TeachingSession session in loaded)
            {
                if (session == null || !session.IsValid() || string.IsNullOrWhiteSpace(session.RoomId))
                {
                    skippedBookings++;
                    continue;
                }
                bookings.Add(session);
            }

            logger.Log("Loaded " + bookings.Count + " bookings (" + skippedBookings + " invalid records skipped)");
            return bookings.Count;
        }

        // LINEAR SEARCH: goes through the room list one by one, returns null if there is no match
        public Room FindRoomById(string id)
        {
            foreach (Room room in rooms)
            {
                if (string.Equals(room.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return room;
                }
            }
            return null;
        }
    }
}

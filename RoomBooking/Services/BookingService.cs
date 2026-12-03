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

        // linear search by room ID (exact match, capital letters do not matter)
        public List<Room> SearchById(string id)
        {
            List<Room> results = new List<Room>();
            foreach (Room room in rooms)
            {
                if (string.Equals(room.Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(room);
                }
            }
            logger.Log("Search by ID '" + id + "' found " + results.Count + " room(s)");
            return results;
        }

        // linear search by room name (part of the name is enough)
        public List<Room> SearchByName(string text)
        {
            List<Room> results = new List<Room>();
            foreach (Room room in rooms)
            {
                if (room.Name.IndexOf(text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(room);
                }
            }
            logger.Log("Search by name '" + text + "' found " + results.Count + " room(s)");
            return results;
        }

        // INSERTION SORT written by hand (no List.Sort). It sorts a copy, so the real list keeps its order.
        // criteria: "capacity", "name" or "id"
        public List<Room> SortRooms(string criteria, bool ascending)
        {
            List<Room> sorted = new List<Room>(rooms);

            for (int i = 1; i < sorted.Count; i++)
            {
                Room current = sorted[i];
                int j = i - 1;

                // move bigger (or smaller) rooms one place to the right
                while (j >= 0 && ComesBefore(current, sorted[j], criteria, ascending))
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }
                sorted[j + 1] = current;
            }

            logger.Log("Sorted rooms by " + criteria + (ascending ? " (ascending)" : " (descending)"));
            return sorted;
        }

        // true if room a must be placed before room b
        private bool ComesBefore(Room a, Room b, string criteria, bool ascending)
        {
            int result;
            if (criteria == "capacity")
            {
                result = a.Capacity.CompareTo(b.Capacity);
            }
            else if (criteria == "name")
            {
                result = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                result = string.Compare(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
            }

            if (ascending)
            {
                return result < 0;
            }
            return result > 0;
        }
    }
}

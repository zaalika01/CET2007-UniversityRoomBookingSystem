# CET2007 - University Room Booking System

- Name: Zaalika
- Student ID: bj17eg
- Module: CET2007 Functional Application Design and Development (Scenario 3)

## What is this project?

This is a console program in C# (Visual Studio 2026, .NET 10) that helps staff find a suitable room for a teaching session and book it. The rooms and the existing bookings are read from JSON files, and everything that happens with the bookings is written to a text log.

The menu has these options:

1. View rooms
2. Check room suitability (shows which rooms fit a session and why the others do not)
3. Create a booking
4. Search rooms (by ID or by name)
5. Sort rooms (by capacity, name or ID)
6. View bookings
7. Exit

## Room types

- Standard Room
- Computer Lab (also needs enough workstations for the students)
- Lecture Theatre (bigger room, it must hold at least 100 people)

Each room has an ID, a name, a capacity and a list of equipment.

## Booking rules

A booking is only created when all of these are true:

- the room has enough capacity
- the room has all the equipment the session needs
- (computer lab) there are enough workstations
- no other booking in the same room overlaps the time (a session that starts when another one ends is fine)

If one rule fails the booking is not created and the program says why.

## How to run it

1. Open `RoomBooking.slnx` in Visual Studio 2026.
2. Right click the `RoomBooking` project and choose "Set as Startup Project".
3. Press Ctrl+F5 to run it.
4. To run the tests, choose Test > Run All Tests.

The data files are in `RoomBooking/Data`. Visual Studio copies them next to the .exe when it builds.

## Project structure

- `Program.cs` - only starts the menu (kept small on purpose)
- `Menu/MenuApp.cs` - the console menu and the input checking
- `Services/BookingService.cs` - loading, search, sort, suitability check and creating bookings
- `Models/` - `Room` (abstract), `StandardRoom`, `ComputerLab`, `LectureTheatre`, `TeachingSession`
- `Storage/` - `IRepository<T>` and `JsonRepository<T>`
- `Logging/Logger.cs` - the log writer
- `Exceptions/BookingException.cs` - my own exception
- `Data/` - `rooms.json`, `bookings.json`, `booking_log.txt` and two sample files with bad data
- `RoomBooking.Tests/` - the test project

## Design choices

- Inheritance and polymorphism: `Room` is an abstract class and the three room types inherit from it. Every room type has its own `CheckSuitability` method, so BookingService can check any room in the same way. For example `ComputerLab` adds the workstation check.
- Interface and generics: `IRepository<T>` is implemented by `JsonRepository<T>`. BookingService only knows the interface, so I can use a fake repository in the tests.
- Singleton pattern: `Logger` has only one object, so all classes write to the same log file.
- Encapsulation: the lists in BookingService are private and the menu only uses its methods.
- Search: a linear search by room ID and by room name.
- Sort: an insertion sort that I wrote myself (no List.Sort). It sorts a copy of the list.
- Collections: `List<T>` for rooms and bookings and a `Dictionary<string, List<string>>` for the suitability results.
- JSON: rooms are saved with a "type" field so the program knows which room class to create. Bookings are saved after every new booking.
- Errors: wrong menu input is asked again. A missing or broken JSON file shows a message and the program keeps running. Records with wrong data (for example a capacity of -5) are skipped. All of this uses `BookingException`.

## Testing

The tests are integration tests. They run the real BookingService with the real rooms, sessions and logger together. Most of them use a fake repository (`FakeRepository<T>`) instead of files, and some use real JSON files in a temp folder. There are 27 tests.

If you want to try the error handling, rename `rooms.json` or copy the content of `sample_malformed_rooms.json` or `sample_invalid_rooms.json` into it and start the program again.

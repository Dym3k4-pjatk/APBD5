using APBD5.Models;

namespace APBD5.Data;

public static class InMemoryDatabase
{
    public static List<Room> Rooms { get; set; } =
    [
        new()
        {
            Id = 1,
            Name = "Lab 101",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 20,
            HasProjector = true,
            IsActive = true
        },

        new()
        {
            Id = 2,
            Name = "Lab 202",
            BuildingCode = "A",
            Floor = 2,
            Capacity = 30,
            HasProjector = true,
            IsActive = true
        },

        new()
        {
            Id = 3,
            Name = "Conference Room",
            BuildingCode = "B",
            Floor = 1,
            Capacity = 15,
            HasProjector = false,
            IsActive = true
        },

        new()
        {
            Id = 4,
            Name = "Workshop Hall",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 50,
            HasProjector = true,
            IsActive = true
        },

        new()
        {
            Id = 5,
            Name = "Old Lab",
            BuildingCode = "C",
            Floor = 1,
            Capacity = 12,
            HasProjector = false,
            IsActive = false
        }
    ];

    public static List<Reservation> Reservations { get; set; } =
    [
        new()
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Jan Nowak",
            Topic = "C# Basics",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 0),
            Status = "confirmed"
        },

        new()
        {
            Id = 2,
            RoomId = 1,
            OrganizerName = "Maria Kowalska",
            Topic = "ASP.NET Core",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(14, 0),
            EndTime = new TimeOnly(16, 0),
            Status = "confirmed"
        },

        new()
        {
            Id = 3,
            RoomId = 2,
            OrganizerName = "Piotr Wiśniewski",
            Topic = "REST API Workshop",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(13, 0),
            Status = "planned"
        },

        new()
        {
            Id = 4,
            RoomId = 4,
            OrganizerName = "Anna Lewandowska",
            Topic = "Scrum Training",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(17, 0),
            Status = "confirmed"
        },

        new()
        {
            Id = 5,
            RoomId = 3,
            OrganizerName = "Tomasz Zieliński",
            Topic = "Consultations",
            Date = new DateOnly(2026, 5, 9),
            StartTime = new TimeOnly(15, 0),
            EndTime = new TimeOnly(16, 0),
            Status = "cancelled"
        }
    ];

    public static int GetRoomId()
    {
        return Rooms.Max(r => r.Id) + 1;
    }

    public static int GetReservationId()
    {
        return Reservations.Max(r => r.Id) + 1;
    }
}
using APBD5.Data;
using APBD5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = InMemoryDatabase.Rooms.AsEnumerable();

        if (minCapacity != null)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity);
        }

        if (hasProjector != null)
        {
            rooms = rooms.Where(r => r.HasProjector == hasProjector);
        }

        if (activeOnly == true)
        {
            rooms = rooms.Where(r => r.IsActive);
        }

        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public ActionResult<Room> GetRoom(int id)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetRoomsByBuilding(string buildingCode)
    {
        var rooms = InMemoryDatabase.Rooms
            .Where(r => r.BuildingCode.ToLower() == buildingCode.ToLower())
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> CreateRoom(Room room)
    {
        room.Id = InMemoryDatabase.GetRoomId();

        InMemoryDatabase.Rooms.Add(room);

        return CreatedAtAction(
            nameof(GetRoom),
            new { id = room.Id },
            room
        );
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, Room room)
    {
        var existingRoom = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);

        if (existingRoom == null)
        {
            return NotFound();
        }

        existingRoom.Name = room.Name;
        existingRoom.BuildingCode = room.BuildingCode;
        existingRoom.Floor = room.Floor;
        existingRoom.Capacity = room.Capacity;
        existingRoom.HasProjector = room.HasProjector;
        existingRoom.IsActive = room.IsActive;

        return Ok(existingRoom);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = InMemoryDatabase.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        var reservations = InMemoryDatabase.Reservations
            .Where(r => r.RoomId == id)
            .ToList();

        if (reservations.Count > 0)
        {
            return Conflict();
        }

        InMemoryDatabase.Rooms.Remove(room);

        return NoContent();
    }
}
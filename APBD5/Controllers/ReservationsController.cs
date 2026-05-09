using APBD5.Data;
using APBD5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = InMemoryDatabase.Reservations.AsEnumerable();

        if (date != null)
        {
            reservations = reservations.Where(r => r.Date == date);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(r => r.Status.ToLower() == status.ToLower());
        }

        if (roomId != null)
        {
            reservations = reservations.Where(r => r.RoomId == roomId);
        }

        return Ok(reservations);
    }

    [HttpGet("{id}")]
    public ActionResult<Reservation> GetReservation(int id)
    {
        var reservation = InMemoryDatabase.Reservations
            .FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> CreateReservation(Reservation reservation)
    {
        var room = InMemoryDatabase.Rooms
            .FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null)
        {
            return BadRequest();
        }

        if (!room.IsActive)
        {
            return BadRequest();
        }

        var exists = InMemoryDatabase.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );

        if (exists)
        {
            return Conflict();
        }

        reservation.Id = InMemoryDatabase.GetReservationId();

        InMemoryDatabase.Reservations.Add(reservation);

        return CreatedAtAction(
            nameof(GetReservation),
            new { id = reservation.Id },
            reservation
        );
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, Reservation reservation)
    {
        var existingReservation = InMemoryDatabase.Reservations
            .FirstOrDefault(r => r.Id == id);

        if (existingReservation == null)
        {
            return NotFound();
        }

        var room = InMemoryDatabase.Rooms
            .FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null || !room.IsActive)
        {
            return BadRequest();
        }

        var exists = InMemoryDatabase.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );

        if (exists)
        {
            return Conflict();
        }

        existingReservation.RoomId = reservation.RoomId;
        existingReservation.OrganizerName = reservation.OrganizerName;
        existingReservation.Topic = reservation.Topic;
        existingReservation.Date = reservation.Date;
        existingReservation.StartTime = reservation.StartTime;
        existingReservation.EndTime = reservation.EndTime;
        existingReservation.Status = reservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = InMemoryDatabase.Reservations
            .FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        InMemoryDatabase.Reservations.Remove(reservation);

        return NoContent();
    }
}
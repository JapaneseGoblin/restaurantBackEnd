using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class ReservationsController : ControllerBase
        {
            private readonly RDbContext _context;

            public ReservationsController(RDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations()
            {
                return await _context.Reservations.ToListAsync();
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Reservation>> GetReservation(int id)
            {
                var reservation = await _context.Reservations.FindAsync(id);

                if (reservation == null)
                {
                    return NotFound();
                }

                return reservation;
            }

            [HttpPost]
            public async Task<ActionResult<Reservation>> PostReservation(Reservation reservation)
            {
                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetReservation", new { id = reservation.Id }, reservation);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> PutReservation(int id, Reservation reservation)
            {
                if (id != reservation.Id)
                {
                    return BadRequest();
                }

                _context.Entry(reservation).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Reservations.Any(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return NoContent();
            }

            
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteReservation(int id)
            {
                var reservation = await _context.Reservations.FindAsync(id);
                if (reservation == null)
                {
                    return NotFound();
                }

                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();

                return NoContent();
            }

            [HttpGet("bydate")]
            public async Task<ActionResult<IEnumerable<Reservation>>> GetReservationsByDate([FromQuery] DateTime date)
            {
                var reservations = await _context.Reservations
                    .Where(r => r.ReservationStart.Date == date.Date)
                    .ToListAsync();

                return reservations;
            }
    }
    }


using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using WebAPI.Model;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public EventController(ApplicationDbContext context)
        {
            _context=context;
        }

        [HttpGet]
        public IActionResult GetEvents()
        {
            var events = _context.Events
                                 .OrderByDescending(e => e.Id)
                                 .ToList();

            return Ok(events);
        }


        [HttpGet("{Id}")]
        public IActionResult GetEvents(int Id)
        {
        var events = _context.Events.Find(Id);
            if(events == null)
            {
                return NotFound();
            }
            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent( EventDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Event data is required.");
            }

            var newEvent = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Startdate = dto.Startdate,
                Enddate = dto.Enddate,
                AllDay = dto.AllDay,
                CreatedAt = DateTime.Now
            };

             _context.Events.Add(newEvent);
              _context.SaveChanges();

            return Ok (newEvent);
        }



        [HttpPut("{Id}")]
        public async Task<IActionResult> EditEventById(int Id , EventDto dto)
        {
            var existingEvent = await _context.Events.FindAsync(Id);

            if (existingEvent == null)
            {
                return NotFound();
            }

            existingEvent.Title = dto.Title;
            existingEvent.Description = dto.Description;
            existingEvent.Startdate = dto.Startdate;
            existingEvent.Enddate = dto.Enddate;
            existingEvent.AllDay = dto.AllDay;
            existingEvent.CreatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(existingEvent);
        }



        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteEventById(int Id)
        {
            var Event =  _context.Events.Find(Id);

            if (Event == null)
            {
                return NotFound();
            }


            _context.Events.Remove(Event);
            _context.SaveChanges();

            return Ok();
        }
    }
}

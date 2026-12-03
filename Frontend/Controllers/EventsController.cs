using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Frontend.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;

        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        // GET: /Events
        // GET: /Events?searchString=conference
        public IActionResult Index(string? searchString)
        {
            var events = string.IsNullOrWhiteSpace(searchString)
                ? _eventRepository.QueryEvents()
                : _eventRepository.QueryEvents(searchString);

            ViewData["SearchString"] = searchString;

            return View(events.ToList());
        }

        [HttpGet("/Events/{eventId:int}")]
        public IActionResult Event(int eventId)
        {
            var qEvent = _eventRepository.GetEventById(eventId);

            if (qEvent is null)
                qEvent = new Common.Models.Event{
                    Title = "Community Concert",
                    Description = "An evening of live music.",
                    Date = new DateTime(2026, 8, 15, 19, 0, 0),
                    Venue = "Riverside Hall",
                    Category = "Music",
                    Organizer = "City Arts",
                    TicketPrice = 25.00m,
                    Capacity = 300,
                    ImagePath = null
                };
                //return NotFound();

            return View(qEvent);
        }
    }
}

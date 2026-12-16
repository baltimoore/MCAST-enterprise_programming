using Common.Models;
using DataAccess.Repositories;
using Frontend.FormModels.Events;
using Frontend.Services.DocumentGeneration;
using Frontend.ViewModels.Events;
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
        public IActionResult Index(
            string? searchString,
            DateTime? from = null,
            DateTime? to = null
        ) {
            var model = new IndexViewModel(searchString:searchString);
            var cutoff = DateTime.Now;
            model.ExpiredEvents = _eventRepository.QueryEvents(
                searchString: searchString,
                to: cutoff
            ).ToList();
            model.UpcomingEvents = _eventRepository.QueryEvents(
                searchString: searchString,
                from: cutoff
            ).ToList();

            return View(model);
        }



        [HttpGet("/Events/{eventId:int}")]
        public IActionResult Event(int eventId)
        {
            var qEvent = _eventRepository.GetEventById(eventId);

            if (qEvent is null)
                return NotFound();

            return View(qEvent);
        }

        [HttpGet("/Events/New")]
        public IActionResult CreateEvent()
        {
            return View();
        }

        [HttpPost("/Events/New")]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEvent(Event e)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception();

                int eventId = _eventRepository.AddEvent(e);
                TempData["message"] = "Event created successfully";

                return Redirect($"/Events/{eventId}");
            }
            catch (Exception)
            {
                TempData["error"] = "Event creation failed. Check your inputs";
            }
            return View(e);
        }

        [HttpGet("/Events/{eventId:int}/Edit")]
        public IActionResult UpdateEvent(int eventId)
        {
            var e = _eventRepository.GetEventById(eventId);

            if (e is null)
                return NotFound();

            var eventItem = new EventRequest
            {
                Title = e.Title,
                Description = e.Description,
                Date = e.Date,
                Venue = e.Venue,
                Category = e.Category,
                Organizer = e.Organizer,
                TicketPrice = e.TicketPrice,
                Capacity = e.Capacity,
                ImagePath = e.ImagePath
            };

            return View(eventItem);
        }

        [HttpPut("/Events/{eventId:int}/Edit")]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEvent(int eventId, EventRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    throw new Exception();

                var updatedEvent = new Event
                {
                    Title = request.Title ?? "",
                    Description = request.Description ?? "",
                    Date = request.Date ?? default,
                    Venue = request.Venue ?? "",
                    Category = request.Category ?? "",
                    Organizer = request.Organizer ?? "",
                    TicketPrice = request.TicketPrice ?? -1,
                    Capacity = request.Capacity ?? -1,
                    ImagePath = request.ImagePath ?? ""
                };

                _eventRepository.UpdateEvent(eventId, updatedEvent);
                TempData["message"] = "Event updated successfully";
                return Redirect($"/Events/{eventId}");
            }
            catch (Exception)
            {
                TempData["error"] = "Event update failed. Try again.";
            }

            return View(request);
        }

        [HttpDelete("/Events/{eventId:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEvent(int eventId)
        {
            try
            {
                var deletedTitle = _eventRepository.DeleteEvent(eventId)
                    ?? throw new Exception();
                TempData["message"] = "Event '" + deletedTitle + "' deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["error"] = "Event deletion failed. Try again.";
                return Redirect($"/Events/{eventId}");
            }
        }



        [HttpPost("/Events/{eventId:int}/Sessions")]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSessionAjax(int eventId, SessionRequest request)
        {
            try
            {
                var e = _eventRepository.GetEventById(eventId);
                if (e is null)
                    ModelState.AddModelError(
                        nameof(request.Title),
                        "Parent event does not exist");

                if (e.Date > request.StartTime)
                    ModelState.AddModelError(
                        nameof(request.StartTime),
                        "The session cannot start before the event.");

                if (!ModelState.IsValid)
                    throw new Exception();

                var newSession = new Session
                {
                    Title = request.Title,
                    Speaker = request.Speaker,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Room = request.Room
                };
                // we don't set session ID here;
                // the repository method does that for us
                _eventRepository.AddSessionToEvent(newSession, eventId);

                // we need to return the list of sessions in the event
                return UpdateSessionsListAjax(eventId);
            }
            catch (Exception)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e =>
                            string.IsNullOrEmpty(e.ErrorMessage)
                                ? e.Exception?.Message
                                : e.ErrorMessage));
                return BadRequest(errors);
            }
        }

        [HttpPut("/Events/{eventId:int}/Sessions")]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSessionAjax(int eventId, int sessionId, SessionRequest request)
        {
            try
            {
                var e = _eventRepository.GetEventById(eventId);
                if (e is null)
                    ModelState.AddModelError(
                        nameof(request.Title),
                        "Parent event does not exist");

                if (e.Date > request.StartTime)
                    ModelState.AddModelError(
                        nameof(request.StartTime),
                        "The session cannot start before the event.");

                if (!ModelState.IsValid)
                    throw new Exception();

                var updatedSession = new Session
                {
                    Title = request.Title,
                    Speaker = request.Speaker,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Room = request.Room,
                    EventId = eventId
                };

                // we don't set session ID here;
                // the repository method does that for us
                _eventRepository.UpdateSession(eventId, sessionId, updatedSession);

                // refresh session list
                return UpdateSessionsListAjax(eventId);
            }
            catch
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e =>
                            string.IsNullOrEmpty(e.ErrorMessage)
                                ? e.Exception?.Message
                                : e.ErrorMessage));
                return BadRequest(errors);
            }
        }

        [HttpDelete("/Events/{eventId:int}/Sessions")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSessionAjax(int eventId, int sessionId)
        {
            try
            {
                var deletedSession = _eventRepository.DeleteSession(eventId, sessionId)
                    ?? throw new Exception();
                TempData["message"] = "Session '" + deletedSession + "' deleted successfully";

                // we need to return the list of sessions in the event
                return UpdateSessionsListAjax(eventId);
            }
            catch
            {
                TempData["error"] = "Event deletion failed. Try again.";
                return BadRequest();
            }
        }



        [HttpPost("/Events/{eventId:int}/Generate")]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateEventDocument(
            [FromServices] DocumentGenerationService dgs,
            int eventId, string documentType, string? layout)
        {
            var qEvent = _eventRepository.GetEventById(eventId);
            if (qEvent is null)
                return NotFound();
            
            byte[] doc = dgs.GenerateDocument(qEvent, documentType, layout);
            string result = dgs.SaveDocument(doc, string.Concat(qEvent.Title, "_", layout));

            // check what we need to return
            if (Path.IsPathRooted(result))
            {
                return PhysicalFile(result, "application/pdf");
            }
            else
            {
                return File(doc, "application/pdf");
            }
        }



        private IActionResult UpdateSessionsListAjax(int eventId)
        {
            var eSessions = _eventRepository.QuerySessionsFromEvent(eventId);
            return PartialView("_SessionsList", eSessions);
        }

    }
}

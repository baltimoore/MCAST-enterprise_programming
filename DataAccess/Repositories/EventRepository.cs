using Common.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly EventDbContext _context;

        public EventRepository(EventDbContext context)
        {
            this._context = context;
        }

        public int AddEvent(Event newEvent)
        {
            this._context.Events.Add(newEvent);
            this._context.SaveChanges();
            return newEvent.Id;
        }

        private IQueryable<Event> QueryEvents()
        {
            return this._context.Events.OrderBy(e => e.Date);
        }

        public IQueryable<Event> QueryEvents(
            string? searchString = null,
            DateTime? from = null,
            DateTime? to = null
        ) {
            IQueryable<Event> eventQuery = this.QueryEvents();

            if (from is not null)
                eventQuery = eventQuery.Where(e => e.Date >= from);
            if (to is not null)
                eventQuery = eventQuery.Where(e => e.Date < to);
            if (!string.IsNullOrWhiteSpace(searchString))
                eventQuery = eventQuery.Where(e =>
                    e.Title.Contains(searchString) ||
                    e.Description.Contains(searchString)
                );

            return eventQuery;
        }

        public Event? GetEventById(int eventId)
        {
            return this.QueryEvents()
                        .Include(e => e.Sessions)
                        .SingleOrDefault(e => e.Id == eventId);
        }

        public Event? UpdateEvent(int eventId, Event updatedEvent)
        {
            var existingEvent = this.GetEventById(eventId);

            if (existingEvent is null)
                return null;

            if (! string.IsNullOrWhiteSpace(updatedEvent.Title))
                existingEvent.Title = updatedEvent.Title;
            if (! string.IsNullOrWhiteSpace(updatedEvent.Description))
                existingEvent.Description = updatedEvent.Description;
            // because we set it to default in Controller, if form does not have value
            if (updatedEvent.Date != default) 
                existingEvent.Date = updatedEvent.Date;
            if (! string.IsNullOrWhiteSpace(updatedEvent.Venue))
                existingEvent.Venue = updatedEvent.Venue;
            if (! string.IsNullOrWhiteSpace(updatedEvent.Category))
                existingEvent.Category = updatedEvent.Category;
            if (! string.IsNullOrWhiteSpace(updatedEvent.Organizer))
                existingEvent.Organizer = updatedEvent.Organizer;
            if (updatedEvent.TicketPrice > 0)
                existingEvent.TicketPrice = updatedEvent.TicketPrice;
            if (updatedEvent.Capacity > 0)
                existingEvent.Capacity = updatedEvent.Capacity;
            // allow also REMOVAL of poster image
            existingEvent.ImagePath = updatedEvent.ImagePath;

            _context.SaveChanges();
            return existingEvent;
        }

        public String? DeleteEvent(int eventId)
        {
            var existingEvent = this.GetEventById(eventId);
            if (existingEvent is null)
                return null;

            this._context.Events.Remove(existingEvent);
            this._context.SaveChanges();
            return existingEvent.Title;
        }

        public void AddSessionToEvent(Session newSession, int eventId)
        {
            try
            {
                // p much the only reason we have a try block
                Event eventObj = this.GetEventById(eventId);

                newSession.EventId = eventObj.Id;
                newSession.Event = eventObj;

                _context.Sessions.Add(newSession);
                _context.SaveChanges();
            }
            catch
            {
                throw new Exception("AddSessionToEvent failed!");
            }
        }

        public IQueryable<Session> QuerySessionsFromEvent(int eventId)
        {
            try
            {
                // check if we have an event with this id
                Event eventObj = this.GetEventById(eventId);
                // k, get sessions
                return this._context.Sessions.Where(s =>
                    s.EventId == eventId
                );
            }
            catch
            {
                throw new Exception("QuerySessionsFromEvent failed!");
            }
        }
        public Session? GetSessionById(int sessionId)
        {
            return this._context.Sessions
                        .SingleOrDefault(s => s.Id == sessionId);
        }
        public Session? GetSessionFromEventById(int eventId, int sessionId)
        {
            return this.QuerySessionsFromEvent(eventId)
                        .SingleOrDefault(s => s.Id == sessionId);
        }

        public Session? UpdateSession(int eventId, int sessionId, Session updatedSession)
        {
            // double-check that the session-event pair is correctly provided
            var existingSession = GetSessionFromEventById(eventId, sessionId);
            if (existingSession is null)
                return null;

            if (! string.IsNullOrWhiteSpace(updatedSession.Title))
                existingSession.Title = updatedSession.Title;
            if (! string.IsNullOrWhiteSpace(updatedSession.Speaker))
                existingSession.Speaker = updatedSession.Speaker;
            // because we set it to default (01-01-0001 00:00:00?) in Controller
            // if form does not have value
            if (! (updatedSession.StartTime == default || updatedSession.StartTime == null))
                existingSession.StartTime = updatedSession.StartTime;
            if (! (updatedSession.EndTime   == default || updatedSession.EndTime   == null))
                existingSession.EndTime = updatedSession.EndTime;
            if (! string.IsNullOrWhiteSpace(updatedSession.Room))
                existingSession.Room = updatedSession.Room;

            _context.SaveChanges();
            return existingSession;
        }

        public string? DeleteSession(int eventId, int sessionId)
        {
            var existingSession = GetSessionFromEventById(eventId, sessionId);
            if (existingSession is null)
                return null;

            this._context.Sessions.Remove(existingSession);
            this._context.SaveChanges();
            return existingSession.Title;
        }
    }
}

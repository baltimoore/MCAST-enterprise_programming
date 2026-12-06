using Common.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class EventRepository : IEventRepository
    {
        private EventDbContext _context;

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

        public IQueryable<Event> QueryEvents()
        {
            return this._context.Events;
        }

        public IQueryable<Event> QueryEvents(string searchString)
        {
            return this.QueryEvents().Where(e =>
                e.Title.ToLower().Contains(searchString.ToLower())
            );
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

            existingEvent.Title = updatedEvent.Title;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.Date = updatedEvent.Date;
            existingEvent.Venue = updatedEvent.Venue;
            existingEvent.Category = updatedEvent.Category;
            existingEvent.Organizer = updatedEvent.Organizer;
            existingEvent.TicketPrice = updatedEvent.TicketPrice;
            existingEvent.Capacity = updatedEvent.Capacity;
            existingEvent.ImagePath = updatedEvent.ImagePath;

            _context.SaveChanges();
            return existingEvent;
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
    }
}

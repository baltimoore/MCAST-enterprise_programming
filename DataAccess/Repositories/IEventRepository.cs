using Common.Models;

namespace DataAccess.Repositories
{
    public interface IEventRepository
    {
        public int AddEvent(Event newEvent);

        public IQueryable<Event> QueryEvents(); // queries ALL events
        public IQueryable<Event> QueryEvents(string searchString);

        public Event? GetEventById(int eventId);
        public Event? UpdateEvent(int eventId, Event updatedEvent);

        public void AddSessionToEvent(Session newSession, int eventId);

        public IQueryable<Session> QuerySessionsFromEvent(int eventId);
    }
}

using Common.Models;

namespace DataAccess.Repositories
{
    public interface IEventRepository
    {
        /*
         * EVENT-SPECIFIC METHODS
         */

        public int AddEvent(Event newEvent);

        public IQueryable<Event> QueryEvents(
            string? searchString = null,
            DateTime? from = null,
            DateTime? to = null
        );

        public Event? GetEventById(int eventId);

        public Event? UpdateEvent(int eventId, Event updatedEvent);

        public String? DeleteEvent(int eventId);

        /*
         * SESSION-SPECIFIC METHODS
         */

        public void AddSessionToEvent(Session newSession, int eventId);

        public IQueryable<Session> QuerySessionsFromEvent(int eventId);
        public Session? GetSessionById(int sessionId);
        public Session? GetSessionFromEventById(int eventId, int sessionId);

        public Session? UpdateSession(int eventId, int sessionId, Session updatedSession);

        public String? DeleteSession(int eventId, int sessionId);
    }
}

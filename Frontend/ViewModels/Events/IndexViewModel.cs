using Common.Models;

namespace Frontend.ViewModels.Events
{
    public class IndexViewModel
    {
        public IndexViewModel(string? searchString)
        {
            this.SearchString = searchString;
        }

        public List<Event> UpcomingEvents { get; set; } = [];
        public List<Event> ExpiredEvents { get; set; } = [];
        public string? SearchString { get; set; }
    }
}

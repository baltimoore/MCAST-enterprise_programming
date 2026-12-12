using Common.Models;
using Frontend.Services.DocumentGeneration.PosterLayouts;

namespace Frontend.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public static readonly Type[] PosterLayouts =
        {
            typeof(ProfessionalLayoutStrategy), // posting as advertisements
            typeof(MinimalLayoutStrategy),      // blank paper bs
            typeof(ConferenceLayoutStrategy)    // within the event
        };

        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            // check if layout is set OR is an actual poster layout
            // if not, we set default
            if (layoutStrategy == null || !PosterLayouts.Contains(layoutStrategy.GetType()))
                layoutStrategy = new ConferenceLayoutStrategy();

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}

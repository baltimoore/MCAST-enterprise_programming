using Common.Models;
using Frontend.Services.DocumentGeneration.PosterLayouts;

namespace Frontend.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            // layout strategy here does not matter, we always use the same one
            layoutStrategy = new ProgrammeLayoutStrategy();

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}

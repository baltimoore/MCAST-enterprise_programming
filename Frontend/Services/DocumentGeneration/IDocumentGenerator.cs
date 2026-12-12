using Common.Models;
using Frontend.Services.DocumentGeneration.PosterLayouts;

namespace Frontend.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}

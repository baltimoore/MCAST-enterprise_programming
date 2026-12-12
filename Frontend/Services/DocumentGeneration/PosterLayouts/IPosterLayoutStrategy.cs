using Common.Models;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public interface IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem);
    }
}

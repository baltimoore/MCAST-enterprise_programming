namespace Frontend.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            return documentType.ToLowerInvariant() switch
            {
                "poster"    => new PosterGenerator(),
                "programme" => new ProgrammeGenerator(),

                _ => throw new ArgumentException("Unsupported generator.", nameof(documentType)),
            };
        }
    }
}

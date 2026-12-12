using Common.Models;
using Frontend.Services.DocumentGeneration.PosterLayouts;
using Frontend.Services.DocumentStorage;

namespace Frontend.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;
        private readonly EventDocumentFactory _documentFactory;

        public DocumentGenerationService(
            IDocumentStorage documentStorage,
            EventDocumentFactory documentFactory
        ) {
            _documentStorage = documentStorage;
            _documentFactory = documentFactory;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return this._documentStorage.ProcessPdf(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(
            Event eventItem,
            string documentType,
            string? layout = null)
        {
            var generator = _documentFactory.CreateGenerator(documentType);

            // pick the layout
            IPosterLayoutStrategy? strat = (layout?.ToLowerInvariant()) switch
            {
                "conference" =>     new ConferenceLayoutStrategy(),
                "minimal" =>        new MinimalLayoutStrategy(),
                "professional" =>   new ProfessionalLayoutStrategy(),
                "programme" =>      new ProgrammeLayoutStrategy(),
                
                _ => null
            };

            return generator.Generate(eventItem, strat);
        }
    }
}

using Common.Models;
using Frontend.Services.DocumentStorage;

namespace Frontend.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;

        public DocumentGenerationService(IDocumentStorage documentStorage)
        {
            this._documentStorage = documentStorage;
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
            // do in Task 4
            throw new NotImplementedException();
        }
    }
}

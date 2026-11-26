namespace Frontend.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private readonly string _documentStoragePath;

        public HostedDocumentStorage(string documentStoragePath)
        {
            this._documentStoragePath = documentStoragePath;
        }

        // saves the PDF on disk, returns a URL to it
        public string ProcessPdf(byte[] documentData, string filename)
        {
            ValidateProcessPdf(documentData, filename);

            string safeName = Path.GetFileName(filename) ?? "file"; // remove whatever extension user might have set
            string storedName = string.Concat(Guid.NewGuid().ToString(), "_", safeName, ".pdf"); // ALWAYS store as .pdf
            string filePath = Path.Combine(this._documentStoragePath, storedName);

            File.WriteAllBytes(filePath, documentData);

            return filePath;
        }

        public void ValidateProcessPdf(byte[] documentData, string filename)
        {
            ArgumentNullException.ThrowIfNull(documentData);

            if (documentData.Length == 0)
                throw new ArgumentException("The document is empty.", nameof(documentData));
        }
    }
}

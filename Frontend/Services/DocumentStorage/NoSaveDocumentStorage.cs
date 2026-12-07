namespace Frontend.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        // returns a PDF doc
        public string ProcessPdf(byte[] documentData, string filename)
        {
            ValidateProcessPdf(documentData);
            return Convert.ToBase64String(documentData);
        }

        public void ValidateProcessPdf(byte[] documentData)
        {
            ArgumentNullException.ThrowIfNull(documentData);

            if (documentData.Length == 0)
                throw new ArgumentException("The document is empty.", nameof(documentData));
        }
    }
}

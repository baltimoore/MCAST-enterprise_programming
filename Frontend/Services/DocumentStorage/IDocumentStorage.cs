namespace Frontend.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        public string ProcessPdf(byte[] documentData, string filename);
    }
}

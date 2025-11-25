using System.Threading.Tasks;

namespace BE.Services.Interfaces
{
    public interface IDocumentProcessorService
    {
        /// <summary>
        /// Extract full text from document using Google Document AI.
        /// </summary>
        /// <param name="fileContent">Byte array of the file</param>
        /// <param name="mimeType">Mime type (e.g. application/pdf, image/png)</param>
        /// <returns>Extracted text</returns>
        Task<string> ExtractTextAsync(byte[] fileContent, string mimeType);
    }
}

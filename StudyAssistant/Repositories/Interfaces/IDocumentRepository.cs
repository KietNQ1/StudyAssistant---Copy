using BE.Models;

namespace BE.Repositories.Interfaces
{
    public interface IDocumentRepository
    {
        Task<List<Document>> GetDocumentsWithCourseByIdsAsync(IEnumerable<int> documentIds);
        Task SaveChangesAsync();
    }
}


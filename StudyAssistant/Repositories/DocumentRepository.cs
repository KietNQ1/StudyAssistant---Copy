using BE.Data;
using BE.Models;
using BE.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BE.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public DocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Document>> GetDocumentsWithCourseByIdsAsync(IEnumerable<int> documentIds)
        {
            var ids = documentIds.ToList();
            if (!ids.Any())
            {
                return new List<Document>();
            }

            return await _context.Documents
                .Where(d => ids.Contains(d.Id))
                .Include(d => d.Course)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}


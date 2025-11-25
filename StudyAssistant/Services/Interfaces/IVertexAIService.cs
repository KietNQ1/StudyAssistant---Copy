using System.Threading.Tasks;

namespace BE.Services.Interfaces
{
    public interface IVertexAIService
    {
        /// <summary>
        /// Generate a full Udemy-style course structure from extracted documents.
        /// </summary>
        /// <param name="documentsContent">Merged text from all sources</param>
        /// <param name="userGoal">User’s learning goal (optional)</param>
        /// <returns>Generated JSON string</returns>
        Task<string> GenerateCourseStructureAsync(string documentsContent, string userGoal = "");
    }
}

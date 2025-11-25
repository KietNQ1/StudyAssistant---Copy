using Microsoft.EntityFrameworkCore;
using BE.Data;
using BE.Models;
using BE.Repositories.Interfaces;

namespace BE.Repositories
{
    public class TopicRepository : ITopicRepository
    {
        private readonly ApplicationDbContext _context;

        public TopicRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // === BASIC CRUD ===
        public async Task<Topic> CreateAsync(Topic topic)
        {
            _context.Topics.Add(topic);
            await _context.SaveChangesAsync();
            return topic;
        }

        public async Task<Topic?> GetByIdAsync(int topicId)
        {
            return await _context.Topics.FindAsync(topicId);
        }

        public async Task<Topic?> GetByIdWithDetailsAsync(int topicId)
        {
            return await _context.Topics
                .Include(t => t.Course)
                .Include(t => t.ParentTopic)
                .Include(t => t.ChildTopics)
                .FirstOrDefaultAsync(t => t.Id == topicId);
        }

        public async Task<Topic> UpdateAsync(Topic topic)
        {
            _context.Topics.Update(topic);
            await _context.SaveChangesAsync();
            return topic;
        }

        public async Task<bool> DeleteAsync(int topicId)
        {
            var topic = await _context.Topics.FindAsync(topicId);
            if (topic == null) return false;

            _context.Topics.Remove(topic);
            await _context.SaveChangesAsync();
            return true;
        }

        // === QUERIES ===
        public async Task<IEnumerable<Topic>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Topics
                .Where(t => t.CourseId == courseId)
                .Include(t => t.Course)
                .Include(t => t.ParentTopic)
                .Include(t => t.ChildTopics)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<IEnumerable<Topic>> GetByParentTopicIdAsync(int parentTopicId)
        {
            return await _context.Topics
                .Where(t => t.ParentTopicId == parentTopicId)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<IEnumerable<Topic>> GetRootTopicsAsync(int courseId)
        {
            return await _context.Topics
                .Where(t => t.CourseId == courseId && t.ParentTopicId == null)
                .Include(t => t.ChildTopics)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<IEnumerable<Topic>> SearchAsync(string searchTerm, int courseId)
        {
            var query = _context.Topics.AsQueryable();

            query = query.Where(t => t.CourseId == courseId);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(t => t.Title.Contains(searchTerm) || 
                                        (t.Description != null && t.Description.Contains(searchTerm)) ||
                                        (t.Content != null && t.Content.Contains(searchTerm)));
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Topic>> GetCompletedTopicsAsync(int courseId)
        {
            return await _context.Topics
                .Where(t => t.CourseId == courseId && t.IsCompleted)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<IEnumerable<Topic>> GetIncompleteTopicsAsync(int courseId)
        {
            return await _context.Topics
                .Where(t => t.CourseId == courseId && !t.IsCompleted)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        // === SPECIFIC QUERIES ===
        public async Task<Topic?> GetByIdAndCourseIdAsync(int topicId, int courseId)
        {
            return await _context.Topics
                .Include(t => t.Course)
                .Include(t => t.ParentTopic)
                .Include(t => t.ChildTopics)
                .FirstOrDefaultAsync(t => t.Id == topicId && t.CourseId == courseId);
        }

        public async Task<bool> ExistsAsync(int topicId)
        {
            return await _context.Topics.AnyAsync(t => t.Id == topicId);
        }

        public async Task<bool> HasChildTopicsAsync(int topicId)
        {
            return await _context.Topics.AnyAsync(t => t.ParentTopicId == topicId);
        }

        public async Task<bool> BelongsToCourseAsync(int topicId, int courseId)
        {
            return await _context.Topics.AnyAsync(t => t.Id == topicId && t.CourseId == courseId);
        }

        public async Task<bool> IsParentOfAsync(int parentTopicId, int childTopicId)
        {
            return await _context.Topics.AnyAsync(t => t.Id == childTopicId && t.ParentTopicId == parentTopicId);
        }

        // === HIERARCHICAL OPERATIONS ===
        public async Task<IEnumerable<Topic>> GetChildTopicsAsync(int parentTopicId)
        {
            return await _context.Topics
                .Where(t => t.ParentTopicId == parentTopicId)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<IEnumerable<Topic>> GetAllDescendantsAsync(int parentTopicId)
        {
            var descendants = new List<Topic>();
            var childTopics = await GetChildTopicsAsync(parentTopicId);
            
            foreach (var child in childTopics)
            {
                descendants.Add(child);
                var grandChildren = await GetAllDescendantsAsync(child.Id);
                descendants.AddRange(grandChildren);
            }
            
            return descendants;
        }

        public async Task<Topic?> GetParentTopicAsync(int topicId)
        {
            var topic = await _context.Topics
                .Include(t => t.ParentTopic)
                .FirstOrDefaultAsync(t => t.Id == topicId);
            
            return topic?.ParentTopic;
        }

        public async Task<IEnumerable<Topic>> GetSiblingsAsync(int topicId)
        {
            var topic = await _context.Topics.FindAsync(topicId);
            if (topic == null) return Enumerable.Empty<Topic>();

            return await _context.Topics
                .Where(t => t.ParentTopicId == topic.ParentTopicId && t.Id != topicId)
                .OrderBy(t => t.OrderIndex)
                .ToListAsync();
        }

        public async Task<int> GetMaxOrderIndexAsync(int courseId, int? parentTopicId = null)
        {
            var query = _context.Topics.Where(t => t.CourseId == courseId);
            
            if (parentTopicId.HasValue)
                query = query.Where(t => t.ParentTopicId == parentTopicId);
            else
                query = query.Where(t => t.ParentTopicId == null);

            if (!await query.AnyAsync()) return 0;
            
            return await query.MaxAsync(t => t.OrderIndex);
        }

        // === STATISTICS ===
        public async Task<int> CountTopicsInCourseAsync(int courseId)
        {
            return await _context.Topics.CountAsync(t => t.CourseId == courseId);
        }

        public async Task<int> CountCompletedTopicsAsync(int courseId)
        {
            return await _context.Topics.CountAsync(t => t.CourseId == courseId && t.IsCompleted);
        }

        public async Task<int> CountChildTopicsAsync(int parentTopicId)
        {
            return await _context.Topics.CountAsync(t => t.ParentTopicId == parentTopicId);
        }

        public async Task<double> GetCompletionPercentageAsync(int courseId)
        {
            var totalTopics = await CountTopicsInCourseAsync(courseId);
            if (totalTopics == 0) return 0;

            var completedTopics = await CountCompletedTopicsAsync(courseId);
            return (double)completedTopics / totalTopics * 100;
        }

        public async Task<int> GetTotalEstimatedTimeAsync(int courseId)
        {
            return await _context.Topics
                .Where(t => t.CourseId == courseId)
                .SumAsync(t => t.EstimatedTimeMinutes);
        }

        // === BULK OPERATIONS ===
        public async Task<bool> UpdateOrderIndexesAsync(Dictionary<int, int> topicOrderUpdates)
        {
            foreach (var update in topicOrderUpdates)
            {
                var topic = await _context.Topics.FindAsync(update.Key);
                if (topic != null)
                {
                    topic.OrderIndex = update.Value;
                }
            }
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkMultipleAsCompletedAsync(IEnumerable<int> topicIds)
        {
            var topics = await _context.Topics
                .Where(t => topicIds.Contains(t.Id))
                .ToListAsync();

            foreach (var topic in topics)
            {
                topic.IsCompleted = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTopicsInCourseAsync(int courseId)
        {
            var topics = await _context.Topics
                .Where(t => t.CourseId == courseId)
                .ToListAsync();

            _context.Topics.RemoveRange(topics);
            await _context.SaveChangesAsync();
            return true;
        }

        // === UTILITY ===
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
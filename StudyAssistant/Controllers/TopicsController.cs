using BE.DTOs.Topics;
using BE.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;
        private readonly ILogger<TopicsController> _logger;

        public TopicsController(ITopicService topicService, ILogger<TopicsController> logger)
        {
            _topicService = topicService;
            _logger = logger;
        }

        /// <summary>
        /// Get all topics for a specific course
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <returns>List of topics</returns>
        [HttpGet("by-course/{courseId}")]
        public async Task<ActionResult<IEnumerable<TopicResponseDto>>> GetTopicsByCourse(int courseId)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var topics = await _topicService.GetTopicsByCourseIdAsync(courseId, userId.Value);
                return Ok(topics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting topics for course {courseId}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get a specific topic by ID
        /// </summary>
        /// <param name="id">Topic ID</param>
        /// <returns>Topic details</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<TopicResponseDto>> GetTopic(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var topic = await _topicService.GetTopicByIdAsync(id, userId.Value);
                if (topic == null)
                {
                    return NotFound($"Topic with ID {id} not found");
                }

                return Ok(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting topic {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Create a new topic
        /// </summary>
        /// <param name="dto">Topic creation data</param>
        /// <returns>Created topic</returns>
        [HttpPost]
        public async Task<ActionResult<TopicResponseDto>> CreateTopic([FromBody] CreateTopicDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var topic = await _topicService.CreateTopicAsync(dto, userId.Value);
                if (topic == null)
                {
                    return BadRequest("Unable to create topic. Course not found or access denied.");
                }

                return CreatedAtAction(nameof(GetTopic), new { id = topic.Id }, topic);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument when creating topic");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating topic");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Update an existing topic
        /// </summary>
        /// <param name="id">Topic ID</param>
        /// <param name="dto">Topic update data</param>
        /// <returns>Updated topic</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<TopicResponseDto>> UpdateTopic(int id, [FromBody] UpdateTopicDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var topic = await _topicService.UpdateTopicAsync(id, dto, userId.Value);
                if (topic == null)
                {
                    return NotFound($"Topic with ID {id} not found");
                }

                return Ok(topic);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating topic {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Delete a topic
        /// </summary>
        /// <param name="id">Topic ID</param>
        /// <returns>Success/failure result</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTopic(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var success = await _topicService.DeleteTopicAsync(id, userId.Value);
                if (!success)
                {
                    return NotFound($"Topic with ID {id} not found");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, $"Cannot delete topic {id}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting topic {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Mark a topic as completed
        /// </summary>
        /// <param name="id">Topic ID</param>
        /// <returns>Success/failure result</returns>
        [HttpPost("{id}/complete")]
        public async Task<IActionResult> MarkTopicAsCompleted(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            try
            {
                var success = await _topicService.MarkAsCompletedAsync(id, userId.Value);
                if (!success)
                {
                    return NotFound($"Topic with ID {id} not found");
                }

                return Ok(new { message = "Topic marked as completed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error marking topic {id} as completed");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Helper method to get user ID from JWT claims
        /// </summary>
        /// <returns>User ID or null</returns>
        private int? GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}
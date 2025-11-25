using BE.DTOs.Courses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BE.Models;
using BE.Services.Interfaces;
using System.Security.Claims;
using System.Text.Json;
using AutoMapper;

namespace BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public CoursesController(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        // GET: api/Courses by User id
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetMyCourses()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var courses = await _courseService.GetUserCoursesAsync(userId.Value);

            // map sang DTO
            var courseDtos = _mapper.Map<IEnumerable<CourseDto>>(courses);

            return Ok(courseDtos);
        }

        // GET: api/Courses/history
        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<CourseHistoryDto>>> GetCreateCourseHistory()
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var history = await _courseService.GetUserCourseHistoryAsync(userId.Value);
            return Ok(history);
        }

        // GET: api/All Courses
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        // GET: api/Courses/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null) return NotFound();

            // Check access permission
            if (!await _courseService.CanUserAccessCourseAsync(userId.Value, id))
                return Forbid();

            return Ok(course);
        }

        // POST: api/Courses
        [HttpPost]
        public async Task<ActionResult<Course>> CreateCourse([FromBody] CreateCourseDto dto)
        {
            var userId = GetUserId();
            // if (userId == null) return Unauthorized();
            if (userId == null)
            {
                userId = 1;
            }

            var course = await _courseService.CreateCourseAsync(dto, userId.Value);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        // POST: api/Courses/GenerateFromDocuments
        [AllowAnonymous]
        [HttpPost("generate-from-documents")]
        public async Task<ActionResult<Course>> GenerateCourseFromDocuments([FromBody] GenerateCourseFromDocumentsDto dto)
        {
            var userId = GetUserId();
            if (userId == null) //return Unauthorized();
            {
                userId = 1;
            }    
            try
            {
                var course = await _courseService.GenerateCourseFromDocumentsAsync(dto, userId.Value);
                return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/Courses/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();
            

            var updatedCourse = await _courseService.UpdateCourseAsync(id, dto, userId.Value);
            if (updatedCourse == null) return NotFound();

            return Ok(updatedCourse);
        }

        // DELETE: api/Courses/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var deleted = await _courseService.DeleteCourseAsync(id, userId.Value);
            if (!deleted) return NotFound();

            return NoContent();
        }

        //Helper: Lấy UserId từ JWT
        private int? GetUserId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return id != null ? int.Parse(id) : null;
        }
    }
}

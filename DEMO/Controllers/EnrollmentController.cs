using DEMO.Data;
using DEMO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DEMO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public EnrollmentController(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> Get()
        {
            var enrollments = await _dbContext.Enrollments.ToListAsync();
            return Ok(enrollments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetById(Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FindAsync();
            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(enrollment);
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> Post(Enrollment enrollment)
        {
            var studentExists = await _dbContext.Students.AnyAsync(s => s.StudentId == enrollment.StudentId);
            var courseExists = await _dbContext.Courses.AnyAsync(c => c.CourseId == enrollment.CourseId);

            if (!studentExists || !courseExists)
            {
                return NotFound("Either the Student or Course does not exist.");
            }

            enrollment.EnrollmentId = Guid.NewGuid();

            _dbContext.Enrollments.Add(enrollment);


            return CreatedAtAction(nameof(GetById), new { id = enrollment.EnrollmentId }, enrollment);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, Enrollment enrollment)
        {
            var existingEnrollment = await _dbContext.Enrollments.FindAsync(id);

            if (existingEnrollment == null)
            {
                return NotFound("Enrollment not found.");
            }

            var studentExists = await _dbContext.Students.AnyAsync(s => s.StudentId == enrollment.StudentId);
            var courseExists = await _dbContext.Courses.AnyAsync(c => c.CourseId == enrollment.CourseId);

            if (!studentExists || !courseExists)
            {
                return BadRequest("The provided Student or Course ID is invalid.");
            }

            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.Semester = enrollment.Semester;

            await _dbContext.SaveChangesAsync();

            return Ok(existingEnrollment);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FindAsync();
            if (enrollment == null)
            {
                return NotFound();
            }
            _dbContext.Enrollments.Remove(enrollment);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
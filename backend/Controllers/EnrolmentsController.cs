using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OLMS.Models;

namespace OLMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrolmentsController : ControllerBase
    {
        private readonly OlmsDbContext _context;

        public EnrolmentsController(OlmsDbContext context)
        {
            _context = context;
        }

        // GET: api/Enrolments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrolments>>> GetEnrollments()
        {
            return await _context.Enrollments.ToListAsync();
        }

        // GET: api/Enrolments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Enrolments>> GetEnrolments(int id)
        {
            var enrolments = await _context.Enrollments.FindAsync(id);

            if (enrolments == null)
            {
                return NotFound();
            }

            return enrolments;
        }

        // PUT: api/Enrolments/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEnrolments(int id, Enrolments enrolments)
        {
            if (id != enrolments.EnrollmentID)
            {
                return BadRequest();
            }

            _context.Entry(enrolments).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnrolmentsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Enrolments
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Enrolments>> PostEnrolments(Enrolments enrolments)
        {
            _context.Enrollments.Add(enrolments);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEnrolments", new { id = enrolments.EnrollmentID }, enrolments);
        }

        // DELETE: api/Enrolments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrolments(int id)
        {
            var enrolments = await _context.Enrollments.FindAsync(id);
            if (enrolments == null)
            {
                return NotFound();
            }

            _context.Enrollments.Remove(enrolments);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EnrolmentsExists(int id)
        {
            return _context.Enrollments.Any(e => e.EnrollmentID == id);
        }
    }
}

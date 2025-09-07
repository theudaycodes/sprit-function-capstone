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
    public class QuizzesController : ControllerBase
    {
        private readonly OlmsDbContext _context;

        public QuizzesController(OlmsDbContext context)
        {
            _context = context;
        }

        // GET: api/Quizzes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Quizzes>>> GetQuizzes()
        {
            return await _context.Quizzes.ToListAsync();
        }

        // GET: api/Quizzes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Quizzes>> GetQuizzes(int id)
        {
            var quizzes = await _context.Quizzes.FindAsync(id);

            if (quizzes == null)
            {
                return NotFound();
            }

            return quizzes;
        }

        // PUT: api/Quizzes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuizzes(int id, Quizzes quizzes)
        {
            if (id != quizzes.QuizID)
            {
                return BadRequest();
            }

            _context.Entry(quizzes).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuizzesExists(id))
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

        // POST: api/Quizzes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Quizzes>> PostQuizzes(Quizzes quizzes)
        {
            _context.Quizzes.Add(quizzes);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetQuizzes", new { id = quizzes.QuizID }, quizzes);
        }

        // DELETE: api/Quizzes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuizzes(int id)
        {
            var quizzes = await _context.Quizzes.FindAsync(id);
            if (quizzes == null)
            {
                return NotFound();
            }

            _context.Quizzes.Remove(quizzes);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool QuizzesExists(int id)
        {
            return _context.Quizzes.Any(e => e.QuizID == id);
        }
    }
}

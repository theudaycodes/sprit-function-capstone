using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OLMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OLMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {
        private readonly OlmsDbContext _context;

        public StudentController(OlmsDbContext context)
        {
            _context = context;
        }

        // GET: api/student
        [HttpGet]
        public async Task<IActionResult> GetStudents() =>
            Ok(await _context.Users.ToListAsync());   // ✅ use Users

        // GET: api/student/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.Users.FindAsync(id);   // ✅ use Users
            return student == null ? NotFound() : Ok(student);
        }

        // POST: api/student
        [HttpPost]
        public async Task<IActionResult> CreateStudent(Users student)
        {
            _context.Users.Add(student);   // ✅ use Users
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudent), new { id = student.UserID }, student);
        }

        // PUT: api/student/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, Users student)
        {
            if (id != student.UserID) return BadRequest();

            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/student/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Users.FindAsync(id);   // ✅ use Users
            if (student == null) return NotFound();

            _context.Users.Remove(student);   // ✅ use Users
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

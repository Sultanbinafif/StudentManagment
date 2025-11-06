using Microsoft.AspNetCore.Mvc;
using StudentManagment.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

using StudentManagment.Application.Services;

namespace StudentManagmentAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentServices _studentService;

        public StudentsController(StudentServices studentService)
        {
            _studentService = studentService;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var students = await _studentService.GetAllAsync();
            return Ok(students);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {

            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/Students
        [HttpPost]
        public async Task<ActionResult> Create(Student student)
        {
            await _studentService.AddAsync(student);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Student student)
        {
            if (id != student.Id)
                return BadRequest();

            var existing = await _studentService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = student.Name;
            existing.Email = student.Email;

            await _studentService.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _studentService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _studentService.DeleteAsync(id);
            return NoContent();
        }
    }
}




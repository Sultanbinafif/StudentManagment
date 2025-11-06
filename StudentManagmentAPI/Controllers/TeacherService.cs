using Microsoft.AspNetCore.Mvc;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using StudentManagment.Infrastructure.Repostriy;

namespace StudentManagmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherService : Controller
    {
        
        
            private readonly ITeacherService _teacherService;

            public TeacherService(ITeacherService teacherService)
            {
                _teacherService = teacherService;
            }

            // GET: api/teachers
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var teachers = await _teacherService.GetAllAsync();
                return Ok(teachers);
            }

            // GET: api/teachers/5
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var teacher = await _teacherService.GetByIdAsync(id);
                if (teacher == null)
                    return NotFound($"Teacher with ID {id} not found.");

                return Ok(teacher);
            }

            // POST: api/teachers
            [HttpPost]
            public async Task<IActionResult> Add([FromBody] Teacher teacher)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _teacherService.AddAsync(teacher);
                return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacher);
            }

            // PUT: api/teachers/5
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] Teacher teacher)
            {
                if (id != teacher.Id)
                    return BadRequest("ID mismatch.");

                var existing = await _teacherService.GetByIdAsync(id);
                if (existing == null)
                    return NotFound($"Teacher with ID {id} not found.");

                await _teacherService.UpdateAsync(teacher);
                return NoContent();
            }

            // DELETE: api/teachers/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var existing = await _teacherService.GetByIdAsync(id);
                if (existing == null)
                    return NotFound($"Teacher with ID {id} not found.");

                await _teacherService.DeleteAsync(id);
                return NoContent();
            }
        }
    }

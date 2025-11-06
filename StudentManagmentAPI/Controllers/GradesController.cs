using Microsoft.AspNetCore.Mvc;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;

namespace StudentManagmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : Controller
    
    {
        
        
            private readonly IGradeService _gradeService;

            public GradesController(IGradeService gradeService)
            {
                _gradeService = gradeService;
            }

            // GET: api/grades
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var grades = await _gradeService.GetAllAsync();
                return Ok(grades);
            }

            // GET: api/grades/5
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var grade = await _gradeService.GetByIdAsync(id);
                if (grade == null)
                    return NotFound($"Grade with ID {id} not found.");

                return Ok(grade);
            }

            // POST: api/grades
            [HttpPost]
            public async Task<IActionResult> Add([FromBody] Grade grade)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _gradeService.AddAsync(grade);
                return CreatedAtAction(nameof(GetById), new { id = grade.Id }, grade);
            }

            // PUT: api/grades/5
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] Grade grade)
            {
                if (id != grade.Id)
                    return BadRequest("ID mismatch.");

                var existing = await _gradeService.GetByIdAsync(id);
                if (existing == null)
                    return NotFound($"Grade with ID {id} not found.");

                await _gradeService.UpdateAsync(grade);
                return NoContent();
            }

            // DELETE: api/grades/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var existing = await _gradeService.GetByIdAsync(id);
                if (existing == null)
                    return NotFound($"Grade with ID {id} not found.");

                await _gradeService.DeleteAsync(id);
                return NoContent();
            }
        }
    }


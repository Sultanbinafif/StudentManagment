using Microsoft.AspNetCore.Mvc;
using StudentManagment.Application.Services;
using StudentManagment.Infrastructure.Data;
using StudentManagment.Domain.InterFaces;

namespace StudentManagmentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectControllwe : Controller
    {
        private readonly ISubjectService _subjectService;

        public SubjectControllwe(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // GET: api/Subject
        [HttpGet]
        public async Task<ActionResult<List<Subject>>> GetAll()
        {
            var subjects = await _subjectService.GetAllAsync();
            return Ok(subjects);
        }

        // GET: api/Subject/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Subject>> GetById(int id)
        {
            var subject = await _subjectService.GetByIdAsync(id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }

        // POST: api/Subject
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Subject subject)
        {
            await _subjectService.AddAsync(subject);
            return CreatedAtAction(nameof(GetById), new { id = subject.Id }, subject);
        }

        // PUT: api/Subject/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] Subject subject)
        {
            if (id != subject.Id)
                return BadRequest();

            await _subjectService.UpdateAsync(subject);
            return NoContent();
        }

        // DELETE: api/Subject/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _subjectService.DeleteAsync(id);
            return NoContent();
        }
    }
}
    

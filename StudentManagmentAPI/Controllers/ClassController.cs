using Microsoft.AspNetCore.Mvc;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;

namespace StudentManagmentAPI.Controllers
{
    public class ClassController : Controller
    {
        
        
            private readonly IClassService _classService;

            public ClassController(IClassService classService)
            {
                _classService = classService;
            }

            // GET: api/Class
            [HttpGet]
            public async Task<ActionResult<List<Class>>> GetAll()
            {
                var classes = await _classService.GetAllAsync();
                return Ok(classes);
            }

            // GET: api/Class/{id}
            [HttpGet("{id}")]
            public async Task<ActionResult<Class>> GetById(int id)
            {
                var @class = await _classService.GetByIdAsync(id);
                if (@class == null)
                    return NotFound();
                return Ok(@class);
            }

            // POST: api/Class
            [HttpPost]
            public async Task<ActionResult> Create([FromBody] Class @class)
            {
                await _classService.AddAsync(@class);
                return CreatedAtAction(nameof(GetById), new { id = @class.Id }, @class);
            }

            // PUT: api/Class/{id}
            [HttpPut("{id}")]
            public async Task<ActionResult> Update(int id, [FromBody] Class @class)
            {
                if (id != @class.Id)
                    return BadRequest();

                await _classService.UpdateAsync(@class);
                return NoContent();
            }

            // DELETE: api/Class/{id}
            [HttpDelete("{id}")]
            public async Task<ActionResult> Delete(int id)
            {
                await _classService.DeleteAsync(id);
                return NoContent();
            }
        }
    }



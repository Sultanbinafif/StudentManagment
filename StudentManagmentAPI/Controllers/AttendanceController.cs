using Microsoft.AspNetCore.Mvc;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;

namespace StudentManagmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // GET: api/attendance
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attendanceRecords = await _attendanceService.GetAllAsync();
            return Ok(attendanceRecords);
        }

        // GET: api/attendance/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _attendanceService.GetByIdAsync(id);
            if (record == null)
                return NotFound($"Attendance record with ID {id} not found.");

            return Ok(record);
        }

        // POST: api/attendance
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Attendance attendance)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _attendanceService.AddAsync(attendance);
                return CreatedAtAction(nameof(GetById), new { id = attendance.Id }, attendance);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // PUT: api/attendance/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Attendance attendance)
        {
            if (id != attendance.Id)
                return BadRequest("ID mismatch.");

            var existing = await _attendanceService.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Attendance record with ID {id} not found.");

            await _attendanceService.UpdateAsync(attendance);
            return NoContent();
        }

        // DELETE: api/attendance/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _attendanceService.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Attendance record with ID {id} not found.");

            await _attendanceService.DeleteAsync(id);
            return NoContent();
        }
    }
}
    
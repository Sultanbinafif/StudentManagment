using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;

namespace StudentManagment.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceService _attendanceRepository;

        public AttendanceService(IAttendanceService attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task AddAsync(Attendance attendance)
        {
            // Example business rule: no duplicate attendance on same date
            var existing = await _attendanceRepository.GetAllAsync();
            if (existing.Any(a => a.StudentId == attendance.StudentId && a.Date == attendance.Date))
                throw new InvalidOperationException("Attendance already marked for this student on this date.");

            await _attendanceRepository.AddAsync(attendance);
        }

        public async Task DeleteAsync(int id)
        {
            await _attendanceRepository.DeleteAsync(id);
        }

        public async Task<List<Attendance>> GetAllAsync()
        {
            return await _attendanceRepository.GetAllAsync();
        }

        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _attendanceRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Attendance attendance)
        {
            await _attendanceRepository.UpdateAsync(attendance);
        }
    }
}

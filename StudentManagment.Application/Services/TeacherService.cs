using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Application.Services
{
 

    namespace StudentManagment.Application.Services
    {
        public class TeacherService : ITeacherService
        {
            private readonly ITeacherService _teacherRepository;

            public TeacherService(ITeacherService teacherRepository)
            {
                _teacherRepository = teacherRepository;
            }

            public async Task<List<Teacher>> GetAllAsync()
            {
                return await _teacherRepository.GetAllAsync();
            }

            public async Task<Teacher?> GetByIdAsync(int id)
            {
                return await _teacherRepository.GetByIdAsync(id);
            }

            public async Task AddAsync(Teacher teacher)
            {
                await _teacherRepository.AddAsync(teacher);
            }

            public async Task UpdateAsync(Teacher teacher)
            {
                await _teacherRepository.UpdateAsync(teacher);
            }

            public async Task DeleteAsync(int id)
            {
                await _teacherRepository.DeleteAsync(id);
            }
        }

    }
}
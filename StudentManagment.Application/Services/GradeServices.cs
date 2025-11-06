using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Application.Services
{
    public class GradeServices : IGradeService
    {
        private readonly IGradeService _gradeRepository;
        public GradeServices(IGradeService gradeRepository)

         {
            _gradeRepository = gradeRepository;
        }

        public async Task<List<Grade>> GetAllAsync()
        {
            return await _gradeRepository.GetAllAsync();
        }

        public async Task<Grade?> GetByIdAsync(int id)
        {
            return await _gradeRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Grade grade)
        {
            await _gradeRepository.AddAsync(grade);
        }

        public async Task UpdateAsync(Grade grade)
        {
            await _gradeRepository.UpdateAsync(grade);
        }

        public async Task DeleteAsync(int id)
        {
            await _gradeRepository.DeleteAsync(id);
        }
    }
}

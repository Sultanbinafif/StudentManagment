using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagment.Application.Services
{


    public class SubjectService : ISubjectService
    {
        private readonly ISubjectService _subjectRepository;

        public async Task<List<Subject>> GetAllAsync() => await _subjectRepository.GetAllAsync();
        public async Task<Subject?> GetByIdAsync(int id) => await _subjectRepository.GetByIdAsync(id);
        public async Task AddAsync(Subject subject) => await _subjectRepository.AddAsync(subject);
        public async Task UpdateAsync(Subject subject) => await _subjectRepository.UpdateAsync(subject);
        public async Task DeleteAsync(int id) => await _subjectRepository.DeleteAsync(id);
    }
}
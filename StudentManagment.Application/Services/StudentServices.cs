using StudentManagment.Domain.Entities;
using StudentManagment.Domain.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Application.Services
{
    public class StudentServices : IStudent
    {
        private readonly IStudent _studentRepository;

        public StudentServices(IStudent studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public Task<IEnumerable<Student>> GetAllAsync()
        {
            return _studentRepository.GetAllAsync();
        }

        public Task<Student?> GetByIdAsync(int id)
        {
            return _studentRepository.GetByIdAsync(id);
        }

        public Task AddAsync(Student student)
        {
            return _studentRepository.AddAsync(student);
        }

        public Task UpdateAsync(Student student)
        {
            return _studentRepository.UpdateAsync(student);
        }

        public Task DeleteAsync(int id)
        {
            return _studentRepository.DeleteAsync(id);
        }
    }
    }

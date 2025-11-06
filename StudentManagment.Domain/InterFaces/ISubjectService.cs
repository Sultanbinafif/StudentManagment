using StudentManagment.Infrastructure.Data;
using System;
    using StudentManagment.Domain.Entities;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Domain.InterFaces
{
    public interface ISubjectService
    {
      
            Task<List<Subject>> GetAllAsync();
            Task<Subject?> GetByIdAsync(int id);
            Task AddAsync(Subject subject);
            Task UpdateAsync(Subject subject);
            Task DeleteAsync(int id);
      
    }
    }


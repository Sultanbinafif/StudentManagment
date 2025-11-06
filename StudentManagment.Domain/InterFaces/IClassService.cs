using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Domain.InterFaces
{
 
        public interface IClassService
        {
            Task<List<Class>> GetAllAsync();
            Task<Class?> GetByIdAsync(int id);
            Task AddAsync(Class @class);
            Task UpdateAsync(Class @class);
            Task DeleteAsync(int id);
        }
}

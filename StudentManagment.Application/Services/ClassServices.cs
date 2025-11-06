using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Application.Services
{
  
    public class ClassServices : IClassService
    {
        private readonly IClassService _classService;
        public ClassServices(IClassService classService)
        {
            _classService = classService;
        }
        public async Task<List<Class>> GetAllAsync()
        {
            return await _classService.GetAllAsync();
        }

        public async Task<Class?> GetByIdAsync(int id)
        {
            return await _classService.GetByIdAsync(id);
        }

        public async Task AddAsync(Class @class)
        {
            await _classService.AddAsync(@class);
           
        }

        public async Task UpdateAsync(Class @class)
        {

          await _classService.UpdateAsync(@class);
                
        
        }

        public async Task DeleteAsync(int id)
        {
            await  _classService.DeleteAsync(id);
        }


    }
}

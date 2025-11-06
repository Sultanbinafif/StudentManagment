using StudentManagment.Domain.Entities;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace StudentManagment.Infrastructure.Repostriy
{
 public class StudentRepository : IStudent
        {
            private readonly AppDbContext _context;

            public StudentRepository(AppDbContext context)
            {
                _context = context;
            }

            // استرجاع جميع الطلاب
            public async Task<IEnumerable<Student>> GetAllAsync()
            {
                return await _context.Students.ToListAsync();
            }

            // استرجاع طالب بالمعرف
            public async Task<Student> GetByIdAsync(int id)
            {
                return await _context.Students.FindAsync(id);
            }

            // إضافة طالب جديد
            public async Task AddAsync(Student student)
            {
                await _context.Students.AddAsync(student);
                await _context.SaveChangesAsync();
            }

            // تحديث طالب
            public async Task UpdateAsync(Student student)
            {
                _context.Students.Update(student);
                await _context.SaveChangesAsync();
            }

            // حذف طالب
            public async Task DeleteAsync(int id)
            {
                var student = await _context.Students.FindAsync(id);
                if (student != null)
                {
                    _context.Students.Remove(student);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Infrastructure.Data
{
    public class Class
    {
            
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int TeacherId { get; set; } // مجرد حقل رقمي بدون FK
    }
}


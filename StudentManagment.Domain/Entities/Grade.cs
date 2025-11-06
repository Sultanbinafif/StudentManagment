using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Infrastructure.Data
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; } // مجرد حقل رقمي
        public int SubjectId { get; set; } // مجرد حقل رقمي
        public decimal Score { get; set; }
        public DateTime Date { get; set; }
    }
}

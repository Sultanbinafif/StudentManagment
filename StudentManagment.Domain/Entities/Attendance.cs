using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagment.Infrastructure.Data
{
    public class Attendance
    {

        public int Id { get; set; }
        public int StudentId { get; set; } // مجرد حقل رقمي
        public DateTime Date { get; set; }
        public bool Status { get; set; } // true = حاضر، false = غائب
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstConsoleApp
{
    public class Student
    {
        private string fullname;
        public string Name
        {
            get
            {
                return fullname.ToUpper();
            }
            set
            {
                fullname = value;
            }
        }
        public int Age { get; set; }
        public double Gpa { get; set; }
    }
}

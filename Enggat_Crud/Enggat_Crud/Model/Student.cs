using System;
using System.Collections.Generic;
using System.Text;

namespace Enggat_Crud.Model
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Program { get; set; }
        public string YearLevel { get; set; }
        public DateTime DateLogin { get; set; }
    }
}

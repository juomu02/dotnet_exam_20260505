using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exam.Entities
{
    public class Grade
    {
        //Grades(Id, StudentId, SubjectId, Mark, Date)
        public int Id { get; set;}
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public double Mark { get; set; }
        public DateTime Date { get; set; }
    }
}
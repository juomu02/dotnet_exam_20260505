using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exam.Entities
{
    public class StudentInGroup
    {
        public int Id {get; set;}
        public int Groupid {get; set;}
        public int StudentId {get; set;}
        public Student Student {get; set;}
        public Group Group {get; set;}
        
    }
}
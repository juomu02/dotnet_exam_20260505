using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exam.Entities
{
    public class Group
    {
        // Groups(Id, Name)
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<StudentInGroup> StudentsInGroups {get; set;}
    }
}
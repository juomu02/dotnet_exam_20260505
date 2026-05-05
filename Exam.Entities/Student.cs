using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exam.Entities
{
    public class Student
    {
        //Students(Id, FirstName, LastName, GroupId)
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int GroupId { get; set; }
        public ICollection<StudentInGroup> StudentInGroups { get; set; }
    }
}
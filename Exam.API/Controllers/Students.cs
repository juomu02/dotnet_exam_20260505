using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Exam.Entities;
using Exam.Repository;

namespace Exam.API.Controllers
{
    [Route("api/[controller]")]
    public class StudentsConstoller : Controller
    {
        private readonly IStudentRepository studentRepository;
        public StudentsConstoller(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        [HttpGet("{id}")]
        public ActionResult<Student> Get(int id)
        {
            return Ok(studentRepository.Get(id));
        }

        [HttpPost("{groupId}/{firstName}/{lastName}")]
        public ActionResult<Student> Add(int groupId, string firstName, string lastName)
        {
            return Ok(studentRepository.Add(groupId, firstName, lastName));
        }
    }
}
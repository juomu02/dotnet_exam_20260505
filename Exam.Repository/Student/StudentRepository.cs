using Exam.Entities;
using Exam.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Exam.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ExamDbContext dbContext;

        public StudentRepository(ExamDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Student> Get(int id)
        {
            return await dbContext.Students.FirstOrDefaultAsync(o => o.Id == id);
        }
        public int Add(int groupId, string firstName, string lastName)
        {
            var student = new Student
            {
                GroupId = groupId,
                FirstName = firstName,
                LastName = lastName
            };
            var entityEntry = dbContext.Students.Add(student);

            dbContext.SaveChanges();

            return entityEntry.Entity.Id;
        }
        public List<Student> GetAllAsync(int groupId)
        {
            return new List<Student>();
        }
    }
}
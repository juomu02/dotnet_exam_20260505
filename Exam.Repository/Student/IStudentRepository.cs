using Exam.Entities;

namespace Exam.Repository
{
    public interface IStudentRepository
    {
        Task<Student> Get(int id);
        int Add(int groupId, string firstName, string lastName);
        List<Student> GetAllAsync(int groupId);
    }
}
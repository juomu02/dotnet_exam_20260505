using Exam.Entities;

namespace Exam.Repository
{
    public interface ISubjectRepository
    {
        int Add(string name);
        void Remove(int id);
        Subject Get(int id);
    }
}
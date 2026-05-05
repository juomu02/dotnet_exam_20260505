using Exam.Entities;

namespace Exam.Repository
{
    public interface IGroupRepository
    {
        int Add(string name);
        void Remove(int id);
        Group Get(int id);
    }
}
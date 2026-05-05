using Exam.Entities;

namespace Exam.Repository
{
    public interface IGradeRepository
    {
        int Add(int studentId, int subjectId, double mark);
        void Remove(int id);
        Group Get(int id);
    }
}
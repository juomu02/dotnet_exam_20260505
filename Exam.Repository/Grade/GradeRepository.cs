using Exam.Entities;

namespace Exam.Repository.Grade
{
    public class GradeRepository : IGradeRepository
    {
        public int Add(int studentId, int subjectId, double mark){
            return 0;
        }
        public void Remove(int id){

        }
        public Group Get(int id){
            return new Group();
        }
    }
}
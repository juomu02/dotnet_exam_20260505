using Exam.Entities;

namespace Exam.Repository
{
    public class SubjectRepository : ISubjectRepository
    {
        public int Add(string name){
            return 0;
        }
        public void Remove(int id){

        }
        public Subject Get(int id){
            return new Subject();;
        }
    }
}
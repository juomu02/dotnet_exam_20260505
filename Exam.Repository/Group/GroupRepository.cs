using Exam.Entities;

namespace Exam.Repository
{
    public class GroupRepository : IGroupRepository
    {
        public int Add(string name)
        {
            return 0;
        }
        public void Remove(int id)
        {

        }
        public Group Get(int id)
        {
            return new Group();
        }
    }
}
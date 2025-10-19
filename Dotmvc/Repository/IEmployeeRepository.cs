using Dotmvc.Models;

namespace Dotmvc.Repository
{
    public interface IEmployeeRepository
    {
        public void Add(Employee obj);
        public void Update(Employee obj);
        public void Delete(int id);
        public List<Employee> GetAll();
        public Employee GetId(int id);
        public void Save();
        
    }
}

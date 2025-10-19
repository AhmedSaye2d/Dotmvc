using Dotmvc.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotmvc.Repository
{
    public class EmployeeRepository:IEmployeeRepository
    {

        private readonly ITIContext context;
        public EmployeeRepository(ITIContext context)
        {
           this.context = context;
        }
        public void Add(Employee obj)
        {
            context.Add(obj);
        }
        public void Update(Employee obj)
        {
            context.Update(obj);
        }
        public void Delete(int id)
        {
            Employee dept = GetId(id);
            context.Remove(dept);
        }
        public List<Employee> GetAll()
        {
            return context.Employees.ToList();
        }
        public Employee GetId(int id)
        {
            return context.Employees.FirstOrDefault(e => e.Id == id);
        }
       
        public void Delete(Employee employee)
        {
            context.Employees.Remove(employee);
            context.SaveChanges();
        }

        public void Save()
        {
            context.SaveChanges();
        }

    }
}


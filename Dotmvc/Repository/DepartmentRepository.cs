using Dotmvc.Models;

namespace Dotmvc.Repository
{
    public class DepartmentRepository: IDepartmentRepository
    {

        private readonly ITIContext context;
        public string Id { get; set; }
        public DepartmentRepository(ITIContext context )
        {
         this.context=context;  
            
            Id=Guid.NewGuid().ToString();
        }
        public void Add(Department obj)
        {
            context.Add(obj);
        }
        public void Update(Department obj) 
        { 
            context.Update(obj);
        }
        public void Delete(int id) 
        { 
           Department dept=GetId(id);
            context.Remove(dept);
        }
        public List<Department> GetaAll()
        {
            return context.Departments.ToList();
        }
        public Department GetId(int id)
        {
            return context.Departments.FirstOrDefault(e => e.Id == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }
    }
}

using Dotmvc.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dotmvc.ViewModel
{
    public class EmpWithDeptViewMode
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string JobTitle { get; set; }
        public int Salary { get; set; }
        public string Address { get; set; }
        public int DepartmentID { get; set; }
        public Department Department { get; set; }

        public List<Department> DeptList { get; set; }  
    }
}

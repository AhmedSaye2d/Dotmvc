using Dotmvc.Models;
using Dotmvc.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dotmvc.Controllers
{
    public class DepartmentController : Controller
    {
        // ITIContext context=new ITIContext();
        IDepartmentRepository departmentRepository;

        IEmployeeRepository employeeRepository;
        public DepartmentController(IDepartmentRepository deptrepo ,IEmployeeRepository emprepo)
        {
            departmentRepository = deptrepo;

            employeeRepository = emprepo;
        }
        public IActionResult Index()
        {
            List<Department> departmentList =departmentRepository.GetaAll();
            return View("Index", departmentList);
        }
        public IActionResult Add()
        {
            return View("Add");
        }
        public IActionResult SaveAdd(Department departmentrequist)
        {
            if (departmentrequist.Name != null)
            {
                departmentRepository.Add(departmentrequist);
                departmentRepository.Save();
                return RedirectToAction("Index");

            }
            return View("Add", departmentrequist);

        }
    }
}

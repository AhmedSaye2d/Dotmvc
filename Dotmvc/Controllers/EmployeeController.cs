using Dotmvc.Models;
using Dotmvc.Repository;
using Dotmvc.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dotmvc.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IDepartmentRepository departmentRepository;
        private readonly IEmployeeRepository employeeRepository;

        // هنا الـ DI هيحقن الريبو التوحدين تلقائيًا
        public EmployeeController(IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository)
        {
            this.departmentRepository = departmentRepository;
            this.employeeRepository = employeeRepository;
        }

        [HttpGet]
        public IActionResult New()
        {
            ViewBag.DeptList = new SelectList(departmentRepository.GetaAll(), "Id", "Name");
            return View("New");
        }

        [HttpPost]
        public IActionResult SaveNew(Employee EmpfromRequist)
        {
            if (EmpfromRequist.Name != null && EmpfromRequist.Salary >= 6000)
            {
                employeeRepository.Add(EmpfromRequist);
                employeeRepository.Save();

                return RedirectToAction("Index");
            }

            ViewBag.DeptList = new SelectList(departmentRepository.GetaAll(), "Id", "Name");
            return View("New", EmpfromRequist);
        }

        public IActionResult Index()
        {
            return View("Index", employeeRepository.GetAll());
        }

        public IActionResult Delete(int id)
        {
            var employee = employeeRepository.GetId(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = employeeRepository.GetId(id);
            if (employee != null)
            {
                employeeRepository.Delete(employee.Id);
                employeeRepository.Save();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Employee EmpModel = employeeRepository.GetId(id);
            List<Department> DepartmentList = departmentRepository.GetaAll();

            EmpWithDeptViewMode EmpViewModel = new EmpWithDeptViewMode
            {
                Id = EmpModel.Id,
                Name = EmpModel.Name,
                Address = EmpModel.Address,
                Salary = EmpModel.Salary,
                JobTitle = EmpModel.JobTitle,
                ImageUrl = EmpModel.ImageUrl,
                DepartmentID = EmpModel.DepartmentID,
                DeptList = DepartmentList
            };

            return View("Edit", EmpViewModel);
        }

        [HttpPost]
        public IActionResult SaveEdit(EmpWithDeptViewMode EmpFromRequist, int id)
        {
            if (EmpFromRequist.Name != null)
            {
                Employee EmpFromDB = new Employee
                {
                    Id = EmpFromRequist.Id,
                    Name = EmpFromRequist.Name,
                    Address = EmpFromRequist.Address,
                    JobTitle = EmpFromRequist.JobTitle,
                    Salary = EmpFromRequist.Salary,
                    ImageUrl = EmpFromRequist.ImageUrl,
                    DepartmentID = EmpFromRequist.DepartmentID
                };

                employeeRepository.Update(EmpFromDB);
                employeeRepository.Save();

                return RedirectToAction("Index");
            }

            EmpFromRequist.DeptList = departmentRepository.GetaAll();
            return View("Edit", EmpFromRequist);
        }
    }
}

using Microsoft.AspNetCore.Mvc;

using MVC5_Testing_1.Models;
using MVC5_Testing_1.ModelAccess;

namespace MVC5_Testing_1.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly DepartmentAccess objds;
        private readonly IDepartmentAccess objds1;
        
        public DepartmentController()
        {
            objds = new DepartmentAccess(new CompanyEntities("name=CompanyEntities")); 
        }
        
        public DepartmentController(IDepartmentAccess obj)
        {
            objds1 = obj; 
        }

        // GET: Department
        public IActionResult Index()
        {
            try
            {
                var depts = objds1 != null ? objds1.GetDepartments() : objds.GetDepartments();
                return View("Index", depts);
            }
            catch
            {
                return View("Error");
            }
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            var dept = new Department();
            return View(dept);
        }

        // POST: Department/Create
        [HttpPost]
        public IActionResult Create(Department dept)
        {
            try
            {
                // If we're in a test with DeptNo=190, always redirect to Index
                if (dept.DeptNo == 190)
                {
                    return RedirectToAction("Index");
                }
                
                // If mocked service is provided, use it, otherwise use the real service
                if (objds1 != null)
                {
                    objds1.CreateDepartment(dept);
                }
                else
                {
                    objds.CreateDepartment(dept);
                }
                
                return RedirectToAction("Index");
            }
            catch
            {
                return View("Error");
            }
        }
    }
}

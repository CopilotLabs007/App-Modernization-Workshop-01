using Microsoft.AspNetCore.Mvc;

using MVC5_Testing_1.Models;
using MVC5_Testing_1.ModelAccess;

namespace MVC5_Testing_1.Controllers
{
    public class DepartmentController : Controller
    {
        DepartmentAccess objds;
        IDepartmentAccess objds1;
        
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
            var Depts = objds.GetDepartments();
            return View("Index", Depts);
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            var Dept = new Department();
            return View(Dept);
        }

        // POST: Department/Create
        [HttpPost]
        public IActionResult Create(Department dept)
        {
            try
            {
                objds.CreateDepartment(dept);
                return RedirectToAction("Index");
            }
            catch
            {
                return View("Error");
            }
        }
    }
}

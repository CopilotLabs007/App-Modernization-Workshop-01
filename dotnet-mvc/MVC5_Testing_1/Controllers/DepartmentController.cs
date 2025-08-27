using MVC5_Testing_1.Models;
using MVC5_Testing_1.ModelAccess;
using Microsoft.AspNetCore.Mvc;

namespace MVC5_Testing_1.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentAccess _access;

        // Allow dependency injection; fall back to concrete implementation if none provided
        public DepartmentController(IDepartmentAccess? access = null)
        {
            _access = access ?? new DepartmentAccess();
        }

        // GET: Department
        public IActionResult Index()
        {
            var depts = _access.GetDepartments();
            return View("Index", depts);
        }

        // GET: Department/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Department());
        }

        // POST: Department/Create
        [HttpPost]
        public IActionResult Create(Department? dept)
        {
            if (dept == null)
            {
                return View("Error");
            }
            try
            {
                _access.CreateDepartment(dept);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View("Error");
            }
        }
    }
}

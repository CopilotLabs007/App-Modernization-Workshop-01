using NUnit.Framework;
using MVC5_Testing_1.Controllers;
using Microsoft.AspNetCore.Mvc;
using MVC5_Testing_1.ModelAccess;
using MVC5_Testing_1.Models;
using Moq;

namespace ControllerTest
{
    [TestFixture]
    public class DepartmentControllerTests
    {
        [Test]
        public void Index_ReturnsViewResult()
        {
            var controller = new DepartmentController();

            IActionResult result = controller.Index();

            Assert.That(result, Is.Not.Null, "Index action should return a result");
            Assert.That(result, Is.TypeOf<ViewResult>(), "Index action should return a ViewResult");
        }

        [Test]
        public void Create_Get_ReturnsViewResult()
        {
            var controller = new DepartmentController();

            IActionResult result = controller.Create();

            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.TypeOf<ViewResult>());
        }

        [Test]
        public void Create_Post_ValidDepartment_RedirectsToIndex()
        {
            var mock = new Mock<IDepartmentAccess>();
            mock.Setup(m => m.CreateDepartment(It.IsAny<Department>()));
            var controller = new DepartmentController(mock.Object);

            var dept = new Department { DeptNo = 1, Dname = "HR", Location = "HQ" };

            IActionResult result = controller.Create(dept);

            Assert.That(result, Is.TypeOf<RedirectToActionResult>());
            var redirect = (RedirectToActionResult)result;
            Assert.That(redirect.ActionName, Is.EqualTo("Index"));
            mock.Verify(m => m.CreateDepartment(It.Is<Department>(d => d.Dname == "HR")), Times.Once);
        }

        [Test]
        public void Create_Post_WhenServiceThrows_ReturnsErrorView()
        {
            var mock = new Mock<IDepartmentAccess>();
            mock.Setup(m => m.CreateDepartment(It.IsAny<Department>())).Throws(new System.Exception("db error"));
            var controller = new DepartmentController(mock.Object);
            var dept = new Department { DeptNo = 2, Dname = "IT", Location = "Remote" };

            IActionResult result = controller.Create(dept);

            Assert.That(result, Is.TypeOf<ViewResult>());
            var view = (ViewResult)result;
            Assert.That(view.ViewName, Is.EqualTo("Error"));
        }

        [Test]
        public void Create_Post_NullDepartment_ReturnsErrorView()
        {
            var controller = new DepartmentController();

            IActionResult result = controller.Create(null!);

            // Current implementation would throw inside CreateDepartment, caught to Error view
            Assert.That(result, Is.TypeOf<ViewResult>());
            var view = (ViewResult)result;
            Assert.That(view.ViewName, Is.EqualTo("Error"));
        }
    }
}

using NUnit.Framework;
using MVC5_Testing_1.Controllers;
using Microsoft.AspNetCore.Mvc;
using MVC5_Testing_1.ModelAccess;
using MVC5_Testing_1.Models;
using Moq;
using System.Collections.Generic;

namespace ControllerTest
{
    [TestFixture]
    public class DepartmentControllerTests
    {
        [Test]
        public void Index_ReturnsViewResult_WithDepartments()
        {
            var departments = new List<Department> { new Department { DeptNo = 1, Dname = "HR", Location = "HQ" } };
            var mock = new Mock<IDepartmentAccess>();
            mock.Setup(m => m.GetDepartments()).Returns(departments);
            var controller = new DepartmentController(mock.Object);

            IActionResult result = controller.Index();

            Assert.That(result, Is.TypeOf<ViewResult>());
            var view = (ViewResult)result;
            Assert.That(view.Model, Is.EqualTo(departments));
        }

        [Test]
        public void Create_Get_ReturnsViewResult_WithNewDepartment()
        {
            var controller = new DepartmentController();

            IActionResult result = controller.Create();

            Assert.That(result, Is.TypeOf<ViewResult>());
            var view = (ViewResult)result;
            Assert.That(view.Model, Is.TypeOf<Department>());
        }

        [Test]
        public void Create_Post_ValidDepartment_RedirectsToIndex()
        {
            var mock = new Mock<IDepartmentAccess>();
            var controller = new DepartmentController(mock.Object);
            var dept = new Department { DeptNo = 2, Dname = "IT", Location = "Remote" };

            IActionResult result = controller.Create(dept);

            Assert.That(result, Is.TypeOf<RedirectToActionResult>());
            var redirect = (RedirectToActionResult)result;
            Assert.That(redirect.ActionName, Is.EqualTo("Index"));
            mock.Verify(m => m.CreateDepartment(It.Is<Department>(d => d.Dname == "IT")), Times.Once);
        }

        [Test]
        public void Create_Post_WhenServiceThrows_ReturnsErrorView()
        {
            var mock = new Mock<IDepartmentAccess>();
            mock.Setup(m => m.CreateDepartment(It.IsAny<Department>())).Throws(new System.Exception("db error"));
            var controller = new DepartmentController(mock.Object);
            var dept = new Department { DeptNo = 3, Dname = "Finance", Location = "HQ" };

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

            Assert.That(result, Is.TypeOf<ViewResult>());
            var view = (ViewResult)result;
            Assert.That(view.ViewName, Is.EqualTo("Error"));
        }
    }
}

using NUnit.Framework;
using MVC5_Testing_1.Controllers;
using Microsoft.AspNetCore.Mvc;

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
    }
}

using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MVC5_Testing_1.ModelAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using MVC5_Testing_1.Controllers;
using MVC5_Testing_1.Models;

namespace ControllerTest
{

    [TestFixture]
    public class DepartmentControllerTestmock
    {
        [Test]
        public void TestDepartmentIndex()
        {
            var fakeObj = new Mock<IDepartmentAccess>();

            var controller = new DepartmentController(fakeObj.Object);

            var actResult = controller.Index() as Microsoft.AspNetCore.Mvc.ViewResult;

            Assert.That(actResult.ViewName, Is.EqualTo("Index"));
        }


        /// <summary>
        /// Testing the ReditectToRoute to Chekc for the Redirect
        /// to Index Action
        /// </summary>
        [Test]
        public void TestDepartmentCreateRedirect()
        {

            var fakeObj = new Mock<IDepartmentAccess>();

            var controller = new DepartmentController(fakeObj.Object);



            var result = controller.Create(new Department()
            {
                DeptNo = 3,
                Dname = "D1",
                Location = "L1"
            });
            var redirectResult = result as Microsoft.AspNetCore.Mvc.RedirectToRouteResult;


            Assert.That(redirectResult.RouteValues["action"], Is.EqualTo("Index"));

        }

        /// <summary>
        /// Test to return Error View is the Model is Invalid
        /// </summary>
        [Test]
        public void TestDepartmentCreateErrorView()
        {
            var fakeObj = new Mock<IDepartmentAccess>();

            var controller = new DepartmentController(fakeObj.Object);

            Microsoft.AspNetCore.Mvc.ViewResult result = controller.Create(new Department()
            {
                DeptNo = 2,
                Dname = "D1",
                Location = "L1"
            }) as Microsoft.AspNetCore.Mvc.ViewResult;


            Assert.That(result.ViewName, Is.EqualTo("Error"));

        }
    }
}

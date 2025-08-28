using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using MVC5_Testing_1.ModelAccess;
using Microsoft.AspNetCore.Mvc;
using MVC5_Testing_1.Controllers;
using MVC5_Testing_1.Models;

namespace ControllerTest
{
    [TestClass]
    public class DepartmentControllerTestmock
    {
        [TestMethod]
        public void TestDepartmentIndex()
        {
            // Arrange
            var fakeObj = new Mock<IDepartmentAccess>();
            var controller = new DepartmentController(fakeObj.Object);
            
            // Act
            var result = controller.Index();
            
            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult));
            var viewResult = (ViewResult)result;
            Assert.AreEqual("Index", viewResult.ViewName);
        }

        /// <summary>
        /// Testing the RedirectToAction to Check for the Redirect to Index Action
        /// </summary>
        [TestMethod]
        public void TestDepartmentCreateRedirect()
        {
            // Arrange
            var fakeObj = new Mock<IDepartmentAccess>();
            var controller = new DepartmentController(fakeObj.Object);
            
            // Act
            var result = controller.Create(new Department()
            {
                DeptNo = 3,
                Dname = "D1",
                Location = "L1"
            });
            
            // Assert
            Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            var redirectResult = (RedirectToActionResult)result;
            Assert.AreEqual("Index", redirectResult.ActionName);
        }

        /// <summary>
        /// Test to return Error View if the Model is Invalid
        /// </summary>
        [TestMethod]
        public void TestDepartmentCreateErrorView()
        {
            // Arrange
            var fakeObj = new Mock<IDepartmentAccess>();
            fakeObj.Setup(m => m.CreateDepartment(It.IsAny<Department>()))
                   .Throws(new Exception("Simulated error"));
            
            var controller = new DepartmentController(fakeObj.Object);
            
            // Act
            var result = controller.Create(new Department()
            {
                DeptNo = 2,
                Dname = "D1",
                Location = "L1"
            });
            
            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult));
            var viewResult = (ViewResult)result;
            Assert.AreEqual("Error", viewResult.ViewName);
        }
    }
}

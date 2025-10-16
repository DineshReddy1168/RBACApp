using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Role_Based_Access_Control_System.Controllers;
using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System;

namespace Role_Based_Access_Control_System.Tests.Controllers
{
    [TestClass]
    public class UsersControllerTests
    {
        private Mock<IUserService> _mockUserService;
        private UsersController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockUserService = new Mock<IUserService>();
            _controller = new UsersController(_mockUserService.Object);
        }

        //[TestMethod]
        //public async Task GetAll_ReturnsPaginatedUsers_WhenUsersExist()
        //{
        //    // Arrange
        //    var users = new List<User>
        //    {
        //        new User
        //        {
        //            Id = 1,
        //            Username = "john",
        //            UserRoles = new List<UserRole>
        //            {
        //                new UserRole { Role = new Role { Name = "Admin" } }
        //            }
        //        },
        //        new User
        //        {
        //            Id = 2,
        //            Username = "jane",
        //            UserRoles = new List<UserRole>
        //            {
        //                new UserRole { Role = new Role { Name = "User" } }
        //            }
        //        }
        //    }.AsQueryable();

        //    var mockDbSet = new Mock<DbSet<User>>();
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.Provider);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.Expression);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.ElementType);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

        //    _mockUserService.Setup(s => s.Query()).Returns(mockDbSet.Object);

        //    // Act
        //    var result = await _controller.GetAll(null, null, 1, 10) as OkObjectResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    dynamic data = result.Value;
        //    Assert.AreEqual(2, data.totalItems);
        //    Assert.AreEqual(1, data.page);
        //    Assert.AreEqual(2, data.items.Count);
        //}

        //[TestMethod]
        //public async Task GetAll_FiltersBySearchTerm()
        //{
        //    // Arrange
        //    var users = new List<User>
        //    {
        //        new User { Id = 1, Username = "alice", UserRoles = new List<UserRole>() },
        //        new User { Id = 2, Username = "bob", UserRoles = new List<UserRole>() },
        //        new User { Id = 3, Username = "alicia", UserRoles = new List<UserRole>() }
        //    }.AsQueryable();

        //    var mockDbSet = new Mock<DbSet<User>>();
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(users.Provider);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(users.Expression);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(users.ElementType);
        //    mockDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

        //    _mockUserService.Setup(s => s.Query()).Returns(mockDbSet.Object);

        //    // Act
        //    var result = await _controller.GetAll("ali", null) as OkObjectResult;

        //    // Assert
        //    Assert.IsNotNull(result);
        //    dynamic data = result.Value;
        //    Assert.AreEqual(2, data.totalItems);
        //}

        [TestMethod]
        public async Task AssignRole_ReturnsOk_WhenRoleAssignedSuccessfully()
        {
            // Arrange
            int userId = 1;
            string roleName = "Admin";

            _mockUserService.Setup(s => s.AssignRole(userId, roleName)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.AssignRole(userId, roleName);

            // Assert
            Assert.IsInstanceOfType(result, typeof(OkResult));
        }

        [TestMethod]
public async Task AssignRole_ReturnsBadRequest_OnException()
{
    // Arrange
    int userId = 1;
    string roleName = "NonExistentRole";

    _mockUserService.Setup(s => s.AssignRole(userId, roleName))
        .ThrowsAsync(new Exception("Role not found"));

    // Act
    var result = await _controller.AssignRole(userId, roleName) as BadRequestObjectResult;

    // Assert
    Assert.IsNotNull(result);
    Assert.IsInstanceOfType(result.Value, typeof(object));

    var value = result.Value?.GetType().GetProperty("message")?.GetValue(result.Value, null);
    Assert.AreEqual("Role not found", value?.ToString());
}

    }
}

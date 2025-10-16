using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Role_Based_Access_Control_System.Controllers;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Role_Based_Access_Control_System.Tests.Controllers
{
    [TestClass]
    public class AuthControllerTests
    {
        private Mock<IUserService> _mockUserService = null!;
        private Mock<ITokenService> _mockTokenService = null!;
        private AuthController _controller = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockUserService = new Mock<IUserService>();
            _mockTokenService = new Mock<ITokenService>();
            _controller = new AuthController(_mockUserService.Object, _mockTokenService.Object);
        }

        [TestMethod]
        public async Task Login_ReturnsOk_WithTokenAndUser_WhenCredentialsAreValid()
        {
            // Arrange
            var loginRequest = new LoginRequest { Username = "john", Password = "password" };

            var user = new User
            {
                Id = 1,
                Username = "john",
                UserRoles = new List<UserRole>
                {
                    new UserRole { Role = new Role { Name = "Admin" } }
                }
            };

            _mockUserService.Setup(s => s.Authenticate(loginRequest.Username, loginRequest.Password))
                .ReturnsAsync(user);

            _mockTokenService.Setup(s => s.GenerateToken(user))
                .Returns("fake-jwt-token");

            // Act
            var result = await _controller.Login(loginRequest) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);

            var data = result.Value as LoginResponse;
            Assert.IsNotNull(data);
            Assert.AreEqual("fake-jwt-token", data.Token);
            Assert.AreEqual(user.Id, data.User.Id);
            Assert.AreEqual(user.Username, data.User.Username);
            CollectionAssert.Contains(data.User.Roles.ToList(), "Admin");
        }

        [TestMethod]
        public async Task Login_ReturnsUnauthorized_WhenUserIsNull()
        {
            // Arrange
            var loginRequest = new LoginRequest { Username = "john", Password = "wrongpassword" };

            _mockUserService.Setup(s => s.Authenticate(loginRequest.Username, loginRequest.Password))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _controller.Login(loginRequest) as UnauthorizedObjectResult;

            // Assert
            Assert.IsNotNull(result);

            var data = result.Value as ErrorResponse;
            Assert.IsNotNull(data);
            Assert.AreEqual("Username or password is incorrect", data.Message);
        }

        [TestMethod]
        public async Task Register_ReturnsOk_WithUserDto_WhenRegistrationSucceeds()
        {
            // Arrange
            var registerRequest = new RegisterRequest { Username = "newuser", Password = "password", Role = "User" };

            var newUser = new User
            {
                Id = 10,
                Username = "newuser",
                UserRoles = new List<UserRole>
                {
                    new UserRole { Role = new Role { Name = "User" } }
                }
            };

            _mockUserService.Setup(s => s.Register(registerRequest.Username, registerRequest.Password, registerRequest.Role))
                .ReturnsAsync(newUser);

            // Act
            var result = await _controller.Register(registerRequest) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var userDto = result.Value as UserDto;
            Assert.IsNotNull(userDto);
            Assert.AreEqual(newUser.Id, userDto.Id);
            Assert.AreEqual(newUser.Username, userDto.Username);
            CollectionAssert.Contains(userDto.Roles.ToList(), "User");
        }

        [TestMethod]
        public async Task Register_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var registerRequest = new RegisterRequest { Username = "newuser", Password = "password", Role = "InvalidRole" };

            _mockUserService.Setup(s => s.Register(registerRequest.Username, registerRequest.Password, registerRequest.Role))
                .ThrowsAsync(new Exception("Role not found"));

            // Act
            var result = await _controller.Register(registerRequest) as BadRequestObjectResult;

            // Assert
            Assert.IsNotNull(result);

            var data = result.Value as ErrorResponse;
            Assert.IsNotNull(data);
            Assert.AreEqual("Role not found", data.Message);
        }
    }

    // Helper DTOs for test deserialization

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserDto User { get; set; } = null!;
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }
}


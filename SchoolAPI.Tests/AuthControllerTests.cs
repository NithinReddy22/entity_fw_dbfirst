using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SchoolAPI.Controllers;
using SchoolAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SchoolAPI.Tests
{
    public class AuthControllerTests
    {
        private SchoolDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<SchoolDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            var context = new SchoolDbContext(options);
            return context;
        }

        private IConfiguration GetConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"Jwt:Key", "SuperSecretKeyThatNeedsToBeLongEnoughForJWT12345!"},
                {"Jwt:Issuer", "SchoolAPI"},
                {"Jwt:Audience", "SchoolUI"}
            };
            
            return new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        [Fact]
        public async Task Register_NewUser_ReturnsOk()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var config = GetConfiguration();
            var controller = new AuthController(context, config);
            
            var newUser = new UserDto
            {
                Name = "Test User",
                Dob = new DateTime(1990, 1, 1),
                Designation = "Student",
                Email = "test@test.com",
                Password = "password123"
            };

            // Act
            var result = await controller.Register(newUser);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Account created successfully.", okResult.Value);
            Assert.Equal(1, context.Users.Count());
        }

        [Fact]
        public async Task Register_ExistingEmail_ReturnsBadRequest()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var existingUser = new User
            {
                Email = "existing@test.com",
                PasswordHash = HashPassword("password123"),
                Name = "Existing",
                Dob = new DateTime(1990, 1, 1),
                Designation = "Student"
            };
            context.Users.Add(existingUser);
            await context.SaveChangesAsync();
            
            var config = GetConfiguration();
            var controller = new AuthController(context, config);
            
            var newUser = new UserDto
            {
                Email = "existing@test.com",
                Password = "password123"
            };

            // Act
            var result = await controller.Register(newUser);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Email already exists.", badRequestResult.Value);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Id = 1,
                Email = "teacher@school.com",
                PasswordHash = HashPassword("password123"),
                Designation = "Teacher",
                Name = "Test Teacher",
                Dob = new DateTime(1985, 5, 15)
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            
            var config = GetConfiguration();
            var controller = new AuthController(context, config);
            var loginDto = new LoginDto { Email = "teacher@school.com", Password = "password123" };

            // Act
            var result = await controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Login_InvalidEmail_ReturnsUnauthorized()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var config = GetConfiguration();
            var controller = new AuthController(context, config);
            var loginDto = new LoginDto { Email = "nonexistent@test.com", Password = "password123" };

            // Act
            var result = await controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Email = "teacher@school.com",
                PasswordHash = HashPassword("password123"),
                Name = "Teacher",
                Dob = new DateTime(1985, 5, 15),
                Designation = "Teacher"
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            
            var config = GetConfiguration();
            var controller = new AuthController(context, config);
            var loginDto = new LoginDto { Email = "teacher@school.com", Password = "wrongpassword" };

            // Act
            var result = await controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using SchoolAPI.Controllers;
using SchoolAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SchoolAPI.Tests
{
    public class StudentControllerTests
    {
        private SchoolDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<SchoolDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            var context = new SchoolDbContext(options);
            return context;
        }

        [Fact]
        public async Task GetAll_ReturnsAllStudents_WhenStudentsExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            context.Students.AddRange(
                new Student { Id = 1, Name = "John Doe", Age = 20, Course = "Computer Science" },
                new Student { Id = 2, Name = "Jane Smith", Age = 22, Course = "Mathematics" }
            );
            await context.SaveChangesAsync();

            var controller = new StudentController(context);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudents = Assert.IsType<List<Student>>(okResult.Value);
            Assert.Equal(2, returnedStudents.Count);
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoStudentsExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new StudentController(context);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudents = Assert.IsType<List<Student>>(okResult.Value);
            Assert.Empty(returnedStudents);
        }

        [Fact]
        public async Task GetById_ReturnsStudent_WhenIdExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var student = new Student { Id = 1, Name = "John Doe", Age = 20, Course = "CS" };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            var controller = new StudentController(context);

            // Act
            var result = await controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedStudent = Assert.IsType<Student>(okResult.Value);
            Assert.Equal(1, returnedStudent.Id);
            Assert.Equal("John Doe", returnedStudent.Name);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenIdDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new StudentController(context);

            // Act
            var result = await controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ValidStudent_ReturnsCreatedAtAction()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new StudentController(context);
            var newStudent = new Student { Name = "New Student", Age = 21, Course = "Physics" };

            // Act
            var result = await controller.Create(newStudent);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnedStudent = Assert.IsType<Student>(createdResult.Value);
            Assert.Equal("New Student", returnedStudent.Name);
            Assert.Equal(1, context.Students.Count());
        }

        [Fact]

        public async Task Update_ValidIdAndStudent_ReturnsNoContent()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var student = new Student { Id = 1, Name = "Original Name", Age = 20, Course = "Math" };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            // Detach the tracked entity to avoid tracking conflict
            context.Entry(student).State = EntityState.Detached;

            var controller = new StudentController(context);
            var updatedStudent = new Student { Id = 1, Name = "Updated Name", Age = 25, Course = "Chemistry" };

            // Act
            var result = await controller.Update(1, updatedStudent);

            // Assert
            Assert.IsType<NoContentResult>(result);
            
            // Verify the update in database
            var studentInDb = await context.Students.FindAsync(1);
            Assert.Equal("Updated Name", studentInDb.Name);
            Assert.Equal(25, studentInDb.Age);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new StudentController(context);
            var student = new Student { Id = 2, Name = "Mismatch", Age = 25, Course = "Math" };

            // Act
            var result = await controller.Update(1, student);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Delete_ValidId_RemovesStudentAndReturnsNoContent()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var student = new Student { Id = 1, Name = "To Delete", Age = 20, Course = "Biology" };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            var controller = new StudentController(context);

            // Act
            var result = await controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Equal(0, context.Students.Count());
        }

        [Fact]
        public async Task Delete_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var controller = new StudentController(context);

            // Act
            var result = await controller.Delete(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models
{
    public partial class SchoolDbContext : DbContext
    {
        public SchoolDbContext() { }

        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<User> Users { get; set; }
    }

    public partial class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Course { get; set; }
    }

    public partial class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime Dob { get; set; }
        public string? Designation { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
    }

    public class UserDto
    {
        public string? Name { get; set; }
        public DateTime Dob { get; set; }
        public string? Designation { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class LoginDto
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
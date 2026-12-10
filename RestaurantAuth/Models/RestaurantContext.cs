using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantAuth.Models
{
    public class Role
    {
        [Key] public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public List<User> Users { get; set; } = new();
    }

    public class User
    {
        [Key] public int UserId { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? Patronymic { get; set; }
        public string? Phone { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        [ForeignKey("Role")] public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
    }

    public class FailReason
    {
        [Key] public int ReasonId { get; set; }
        public string ReasonDescription { get; set; } = string.Empty;
    }

    public class LoginHistory
    {
        [Key] public int Id { get; set; }
        public string AttemptedLogin { get; set; } = string.Empty;
        
        [ForeignKey("User")] public int? UserId { get; set; }
        public User? User { get; set; }

        public DateTime AttemptTime { get; set; }
        public bool IsSuccess { get; set; }

        [ForeignKey("FailReason")] public int? ReasonId { get; set; }
        public FailReason? FailReason { get; set; }
    }

    public class RestaurantContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<FailReason> FailReasons { get; set; }
        public DbSet<LoginHistory> LoginHistory { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=7pzRPM;Username=a1234;Password=04773");
        }
    }
}

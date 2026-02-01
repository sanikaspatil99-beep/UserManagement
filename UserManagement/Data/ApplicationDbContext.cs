using System.Collections.Generic;
using System;
using UserManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace UserManagement.Data
{
    public class ApplicationDbContext: DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Login> AdminLogin { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using Ragnar.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ragnar.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=ragnar.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }

    }
}

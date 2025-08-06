using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class ProjectContext:DbContext
    {
        //public ProjectContext()
        //{
        //}

        public ProjectContext(DbContextOptions<ProjectContext> options)
            : base(options)
        {
        }
        public virtual DbSet<User>Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e=>e.UserId);
                entity.Property(e => e.FirstName).HasMaxLength(20).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(30).IsRequired();
                entity.Property(e => e.Password).HasMaxLength(20).IsRequired();
                entity.Ignore(e => e.ConfirmPassword);
            });
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId);
                entity.Property(e => e.Title).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.ImagePath).HasMaxLength(1000);
                entity.HasOne(e=>e.Category).WithMany(e=>e.Products).HasForeignKey(e=>e.CategoryId);
            });
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.Name).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200); 
            });
        }
    }
}

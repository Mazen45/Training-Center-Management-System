using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace TrainingCenterManagementSystem.Models
{

    public class TCMSContext : DbContext
    {

        public DbSet<Secretary> Secretaries { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<TrainingGroup> TrainingGroups { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=localhost\SQLEXPRESS;Database=TCMSDB;
            Trusted_Connection=True;
            TrustServerCertificate=True;");
        }


        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            // Default mapping strategy: TPH

            //     modelBuilder.Entity<User>()
            // .UseTptMappingStrategy();


            modelBuilder.Entity<User>().UseTpcMappingStrategy();

        }


    


}
}

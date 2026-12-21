using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace TrainingCenterManagementSystem
{

    public class TCMSContext : DbContext
    {

        public DbSet<Secretary> Secretaries;
        public DbSet<Trainee> Trainees;
        public DbSet<Trainer> Trainers;
        public DbSet<Course> Courses;
        public DbSet<TrainingGroup> TrainingGroups;
        public DbSet<Payment> Payments;
        public DbSet<Registration> Registrations;


    }
}

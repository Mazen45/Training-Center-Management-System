using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public decimal Fee { get; set; }

        //Navigation Propery, 
        public int trainerId { get; set; }
        public Trainer Trainer { get; set; }
        public int traineeId { get; set; }
        public ICollection<Trainee> Trainees { get; set; }

        public int TrainingGroupId { get; set; }
        public ICollection<TrainingGroup> TrainingGroups { get; set;}


        public int RegistrationId { get; set; }
        public ICollection<Registration> Registrations { get; set; } 



    }
}

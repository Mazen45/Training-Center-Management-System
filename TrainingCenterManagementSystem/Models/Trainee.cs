using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Trainee: User
    {

        public string? Phone { get; set;}
        
        //Navigation Properties
        public int CourseId { get; set; }
        public ICollection<Course>? Courses { get; set; }

        public int RegistrationId { get; set; }
        public ICollection<Registration>? Registrations { get; set;}

        public int TrainingGroupId { get; set; }
        public ICollection<TrainingGroup> TrainingGroups { get; set; }


    }
}

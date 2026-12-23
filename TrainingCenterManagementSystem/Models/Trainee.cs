using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Trainee: User
    {

        public string Phone { get; set;}
        public int CourseId { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}

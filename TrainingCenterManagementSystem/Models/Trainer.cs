using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Trainer: User
    {

        public decimal Salary { get; set; }
        public ICollection<Course>? Courses {get; set;}
    }
}

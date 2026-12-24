using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Registration
    {

        public int Id { get; set; }
        public DateTime RegistrationDate  { get; set; }
        public double? Result { get; set; }


        //Navigation Properties
        public int TraineeId { get; set; }
        public Trainee? Trainee { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public int PaymentId { get; set; }
        public ICollection<Payment> Payments { get; set; } 
    }
}

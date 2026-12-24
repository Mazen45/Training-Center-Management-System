using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class Trainee: User
    {

        public string? Phone { get; set;}
        
        //Navigation Properties

        public ICollection<Registration>? Registrations { get; set;}

        public ICollection<TrainingGroup> TrainingGroups { get; set; }


    }
}

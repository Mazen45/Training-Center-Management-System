using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public abstract class User {
    
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

    }
   
}

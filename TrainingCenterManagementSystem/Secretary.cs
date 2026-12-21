using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrainingCenterManagementSystem
{
    public class Secretary: User
    {
     

        public string Username { get; set; }
        public string Password { get; set;}
    }
}

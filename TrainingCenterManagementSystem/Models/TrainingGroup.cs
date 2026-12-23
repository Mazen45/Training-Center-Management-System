using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    public class TrainingGroup
    {

        public int TrainingGroupId { get; set; }
        public string Time { get; set; }
        public string Room { get; set; }


        //Navigation Properties: A training group can be for one course only.
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int TraineeId { get; set; }
        public ICollection<Trainee> Trainees { get; set; }

    }
}

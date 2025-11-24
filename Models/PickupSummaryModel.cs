using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
  public  class PickupSummaryModel
    {
        public int Total { get; set; }
        public int Assigned { get; set; }
        public int Un_Assigned { get; set; }
        public int Accepted { get; set; }
        public int Rejected { get; set; }
        public int Attempted { get; set; }
        public int Failed { get; set; }
        public int Picked { get; set; }
        public int Null_Pickup { get; set; }
        public int InProgressLeopards { get; set; }
    
    }
}


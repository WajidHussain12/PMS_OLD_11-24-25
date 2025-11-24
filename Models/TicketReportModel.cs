using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
  public  class TicketReportModel
    {
        public int ReportType { get; set; }
        public string Zone { get; set; }
        public string City { get; set; }
        public int[] CityID { get; set; }
        public int[] RegionId { get; set; }
        public int[] ZoneId { get; set; }
        public int ClientId { get; set; }
        public string Leopards { get; set; }
        public int Total_Pickup_Assigned { get; set; }
        public int Attempted { get; set; }
        public int Reject { get; set; }
        public int InProgress { get; set; }
        public int NullPickup { get; set; }
        public int Picked { get; set; }
        public int Within_SLA { get; set; }
        public int SLA_Exceed { get; set; } 
        public int SLA_Exceed_30_Min { get; set; }
        public int SLA_Exceed_60_Min { get; set; }
        public int Above_1Hrs_SLA_Exceed { get; set; }
        public List<CityModel> CityList { get; set; }
        public List<ZoneModel> ZoneList { get; set; }
        public List<ZoneModel> RegionList { get; set; }
        public UserModel User { get; set; }
    }
}

















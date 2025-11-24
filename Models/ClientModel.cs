using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
  public  class ClientModel
    {
        public uint CityId { get; set; }
        public List<CityModel> CityList { get; set; }
        public List<VehicleModel> vehicleList { get; set; }
        public List<CourierModel> CouriersList { get; set; }
        public int Trans_Id { get; set; }
        public string CLNT_ID { get; set; }
        public string CLNT_NAME { get; set; }
        public string NameWithID { get; set; }
        public string clnt_branch { get; set; }
        public string ACNT_OPEN_DATE { get; set; }
        public string ADDRESS { get; set; }
        public string ADDRESS2 { get; set; }
        public string Cell1 { get; set; }
        public string LandMark { get; set; }
        public string CONT_PERSON1 { get; set; }
        public string CPCell { get; set; }
        public string CLNT_STATUS_CODE { get; set; }
        public string recovery_city { get; set; }
        public string Email { get; set; }
        public string Cour_id { get; set; }
        public string RouteCode { get; set; }
        public string Sale_id { get; set; }
        public string pd_shipment { get; set; }
        public string pd_weight { get; set; }
        public bool IsScheduleActive { get; set; }
        public int CreatedBy { get; set; }
        public List<ClientCalendar> ClntCalendarDetail { get; set; }
        public UserModel User { get; set; }



    }
}




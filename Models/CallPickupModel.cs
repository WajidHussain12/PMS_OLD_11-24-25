using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{

public class CallPickupModel


{

        public int id { get; set; }
        public string CP_Cell { get; set; }
        public string CP_Name { get; set; }
        public string CP_Email { get; set; }
        public string LandMark { get; set; }
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string PickupDate { get; set; }
        public int pickup_type_id { get; set; }
        public int client_p_id  { get; set; }
        public string route_code { get; set; }
        public string courier_id  { get; set; }
        public string CourierName { get; set; }
        public string CourierNameWithId { get; set; }
        public string Address  { get; set; }
        public string shipment_category_id { get; set; }
        public int pieces { get; set; }
        public decimal weight  { get; set; }
        public int req_city_id  { get; set; }
        public int pick_city_id  { get; set; }
        public int dstn_city_id { get; set; }
        public int current_status  { get; set; }
        public string current_remarks  { get; set; }
        public int calendar_id  { get; set; }
        public int sla_id { get; set; }
        public int source_id  { get; set; }
        public int vehicle_type_id  { get; set; }
        public TimeSpan start_time  { get; set; }
        public TimeSpan end_time { get; set; }
       
        public int updated_by { get; set; }
       
        public int created_by { get; set; }
        public bool is_active  { get; set; }
        public bool is_completed { get; set; }
        public bool is_SMS_sent { get; set; }
        public string p_Latitude { get; set; }
        public string p_Longitude { get; set; }
        public string City { get; set; }
        public string Zone { get; set; }
        public int CourierLocationID { get; set; }

        public List<CityModel> CityList { get; set; }
        public List<LocationModel> locList { get; set; }
        public List<VehicleModel> vehicleList { get; set; }
        public List<SLA_Model> SLA_List { get; set; }
        public List<PickupTypeModel> PickupTypeList { get; set; }
        public List<CourierModel> CourierList { get; set; }
        public List<StatusModel> statusList { get; set; }
        public  UserModel User { get; set; }

        public string p_start_time { get; set; }
        public string p_end_time { get; set; }
    }
}

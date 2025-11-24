using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class FcmTokenModel
    {
        public string EmpNo { get; set; }
        public string Token { get; set; }
        public int AppID { get; set; }
    }


    public class CourierFcmTokenModel
    {
        public string CourierCode { get; set; }
        public string CourierName { get; set; }
        public string FcmToken { get; set; }
        public string CityID { get; set; }

        public string CityName { get; set; }


    }
}

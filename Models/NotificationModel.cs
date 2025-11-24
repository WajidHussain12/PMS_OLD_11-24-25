using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
   public class NotificationModel
    {
       
            // [JsonProperty("deviceId")]
            public string DeviceId { get; set; }

            // [JsonProperty("isAndroiodDevice")]
            public bool IsAndroiodDevice { get; set; }

            //[JsonProperty("title")]
            public string Title { get; set; }

            // [JsonProperty("body")]
            public string Body { get; set; }

            // [JsonProperty("ApplicationType")]
            public string ApplicationType { get; set; }

        }


        public class ResponseModel
        {
            // [JsonProperty("isSuccess")]
            public bool IsSuccess { get; set; }

            //[JsonProperty("message")]
            public string Message { get; set; }
        }

        public class RiderTrackingModel
        {
            // [JsonProperty("cityId")]
            public string cityId { get; set; }


            // [JsonProperty("isSuccess")]
            public string isSuccess { get; set; }


            // [JsonProperty("latitude")]
            public string latitude { get; set; }
            // [JsonProperty("longitude")]
            public string longitude { get; set; }
            //[JsonProperty("time")]
            public string time { get; set; }


            //[JsonProperty("message")]
            public string Message { get; set; }


        }
    }


using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class SmsLogModel
    {
        public int SmsApiUserId { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "User Name is Required")]
        public string UserName { get; set; }
        public string Application { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Mobile Number is Required")]
        public string MobileNo { get; set; }
        public string Message { get; set; }
        public DateTime SendingDateTime { get; set; }
        public string Response { get; set; }
        public string Remarks { get; set; }
        public int? ErrorNo { get; set; }
        public string Status { get; set; }
        public string StatusMessage { get; set; }
        public string MessageId { get; set; }
        public string Sender { get; set; }
        public string ConsignmentNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Source { get; set; }
        public string Segment { get; set; }
        public string SMSReceiverType { get; set; }
        public string SMSType { get; set; }
        public DateTime BookingDate { get; set; }
        public int PCS { get; set; }
        public decimal Weight { get; set; }
        public string ShipperOrClient { get; set; }
        public string Consignee { get; set; }
        public string PODStatus { get; set; }
        public string Receivedby { get; set; }
        public string Relation { get; set; }
        public string Reason { get; set; }

        [Required(ErrorMessage = "Host Name is Required")]
        public string Host { get; set; }
        public bool Mask { get; set; }

        public string SourceMobileNo { get; set; }
    }
}

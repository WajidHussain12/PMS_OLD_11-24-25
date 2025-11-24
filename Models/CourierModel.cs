using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class CourierModel
    {
        public string CourierId { get; set; }
        public string CourierName { get; set; }
        public string CourierNameWithID { get; set; }
        public string StationId { get; set; }
        public int LocationId { get; set; }
    }
}
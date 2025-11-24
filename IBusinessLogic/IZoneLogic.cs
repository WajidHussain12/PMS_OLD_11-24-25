using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBusinessLogic
{
    public interface IZoneLogic
    {
        Task<List<ZoneModel>> FillAssignZones(int userid, int[] regionid);
        Task<List<ZoneModel>> FillAssignRegions(int userid);
      
    }
}

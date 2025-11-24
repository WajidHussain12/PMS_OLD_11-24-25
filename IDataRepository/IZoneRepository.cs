using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
    public interface IZoneRepository
    {
        Task<List<ZoneModel>> FillAssignZones(int userid, int[] regionid);
        Task<List<ZoneModel>> FillAssignRegions(int userid);
    }
}

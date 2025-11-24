using DataRepository;
using IBusinessLogic;
using IDataRepository;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class BL_Zone : IZoneLogic
    {
        IZoneRepository _IZoneRepo;

        public BL_Zone()
        {
            _IZoneRepo = new ZoneRepository();
        }
        public async Task<List<ZoneModel>> FillAssignZones(int userid, int[] regionid)
        {
            try
            {
                List<ZoneModel> zoneList = await _IZoneRepo.FillAssignZones(userid, regionid);
                return zoneList;


            }
            catch 
            {
                return null;
            }

            
        }
        public async Task<List<ZoneModel>> FillAssignRegions(int userid)
        {
            try
            {
                List<ZoneModel> zoneList = await _IZoneRepo.FillAssignRegions(userid);
                return zoneList;


            }
            catch
            {
                return null;
            }


        }
    }
}

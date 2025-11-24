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
   public class BL_Vehicle: IVehicle
    {
        IVehicleRepo _IVehicleRepo;

        public BL_Vehicle()
        {
            _IVehicleRepo = new VehicleRepo();
        }
        public async Task<List<VehicleModel>> GetVehicles()
        {
            try
            {
                List<VehicleModel> vehicleList = await _IVehicleRepo.GetVehicles();
                return vehicleList;


            }
            catch
            {
                return null;
            }


        }
    }
}

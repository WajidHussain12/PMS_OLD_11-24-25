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
   public class BL_PickupType : IPickupType
    {
        IPickupTypeRepo _IPTRepo;

        public BL_PickupType()
        {
            _IPTRepo = new PickupTypeRepo();
        }
        public async Task<List<PickupTypeModel>> GetPickupTypeList()
        {
            try
            {
                List<PickupTypeModel>  objPT = await _IPTRepo.GetPickupTypeList();
                return objPT;


            }
            catch
            {
                return null;
            }


        }
    }
}

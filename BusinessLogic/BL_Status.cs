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
   public class BL_Status : IStatus
    {
        IStatusRepo _IStRepo;

        public BL_Status()
        {
            _IStRepo = new StatusRepo();
        }
        public async Task<List<StatusModel>> GetStatusList()
        {
            try
            {
                List<StatusModel> statusList = await _IStRepo.GetStatusList();
                return statusList;


            }
            catch
            {
                return null;
            }


        }
    }
}

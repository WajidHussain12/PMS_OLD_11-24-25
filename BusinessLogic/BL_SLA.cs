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
   public class BL_SLA : ISLA
    {
        ISLARepo _ISLARepo;

        public BL_SLA()
        {
            _ISLARepo = new SLARepo();
        }
        public async Task<List<SLA_Model>> GetSLAList()
        {
            try
            {
                List<SLA_Model> slaList = await _ISLARepo.GetSLAList();
                return slaList;


            }
            catch
            {
                return null;
            }


        }
    }
}

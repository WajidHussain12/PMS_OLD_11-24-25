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
  public  class BL_CallPickup: ICallPickup
    {
        ICallPickupRepo _ICPRepo;
        
        public BL_CallPickup()
        {
            _ICPRepo = new CallPickupRepository();
        }
        public async Task<string> SaveCallPickup(CallPickupModel model)
        {
            string message = string.Empty;
            try
            {
                message = await _ICPRepo.SaveCallPickup(model);

            }
            catch (Exception ex)
            {

                message = ex.Message;
            }

            return message;
        }
        public async Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate, int pickupTypeId, int statusID)
        {
            try
            {
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<PickupListModel> objPT = await _ICPRepo.GetCallPickupData(cityId,  fromDate,  toDate,  pickupTypeId,  statusID);
                return objPT;


            }
            catch
            {
                return null;
            }


        }

        public async Task<CallPickupModel> GetCallPickupRecordById(int recordID)
        {
            try
            {

                CallPickupModel objPT = await _ICPRepo.GetCallPickupRecordById(recordID);
                return objPT;


            }
            catch
            {
                return null;
            }


        }

        public async Task<FcmTokenModel> GetFcmToken(string courierId, int cityID)
        {
            try
            {

                FcmTokenModel obFcm = await _ICPRepo.GetFcmToken(courierId, cityID);
                return obFcm;


            }
            catch
            {
                return null;
            }


        }

        public async Task<dynamic> GetZoneWiseBOOPS(int cityId, int serviceTypeId, int issueTypeId)
        {
            var objPT = await _ICPRepo.GetZoneWiseBOOPS(cityId, serviceTypeId, issueTypeId);
            return objPT;
        }

    }
}

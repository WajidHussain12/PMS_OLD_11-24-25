using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
   public interface ICallPickupRepo
    {
        Task<string> SaveCallPickup(CallPickupModel model);
        Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate, int pickupTypeId, int statusID);
        Task<CallPickupModel> GetCallPickupRecordById(int recordID);
        Task<FcmTokenModel> GetFcmToken(string courierId, int cityID);

        Task<dynamic> GetZoneWiseBOOPS(int cityId, int serviceTypeId, int issueTypeId);
    }
}

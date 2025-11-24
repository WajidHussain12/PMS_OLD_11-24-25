using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
    public interface IShufflingRepo
    {
        Task<List<CourierModel>> GetCouriers(int cityId);
        Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate , string statusID, string LocationID, int pTypeID);
        Task<List<PickupListModel>> GetCallPickupLogData(int ticketID);
        Task<List<PickupSummaryModel>> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID);
        Task<string> ShuffleCourier(CallPickupModel model);
        Task<string> ShuffleStatus(CallPickupModel model);
        Task<FcmTokenModel> GetFcmToken(string courierId, int cityID);
    }
}

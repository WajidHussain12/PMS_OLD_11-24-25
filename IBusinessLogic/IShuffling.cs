using Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IBusinessLogic
{
    public interface IShuffling
    {

        Task<ExcelUploadResult> UploadCallPickupData(MemoryStream fileStream, int userId);
        Task<List<CourierModel>> GetCouriers(int cityId);
        Task<List<PickupListModel>> GetCallPickupData(int cityId, string fromDate, string toDate, string statusID, string LocationID, int pTypeID);
        Task<List<PickupSummaryModel>> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID);
        Task<List<PickupListModel>> GetCallPickupLogData(int ticketID );
        Task<string> ShuffleCourier(CallPickupModel model);
        Task<string> ShuffleStatus(CallPickupModel model);
        Task<FcmTokenModel> GetFcmToken(string courierId, int cityID);
    }
}

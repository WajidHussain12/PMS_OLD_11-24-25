using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDataRepository
{
  public  interface IReportsRepo
    {
        Task<List<dynamic>> GetTicketReportData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, int userID, int rType, string clientID);
        Task<List<StatusModel>> GetTicketReportSummaryData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID);
        Task<List<CallPickupModel>> GetMarkersData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID);


        //SAHIL SAGHEER AKHTER Working
        Task<CourierFcmTokenModel> GetFcmToken(string courierId, int cityID);
    }
}

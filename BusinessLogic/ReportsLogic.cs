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
   public class ReportsLogic: IReportsLogic
    {
        IReportsRepo reportsRepo;
        public ReportsLogic()
        {
            reportsRepo = new ReportsRepo();
        }

        public async Task<List<dynamic>> GetTicketReportData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, int userID, int rType, string clientID)
        {
            try
            {
                zoneIds = zoneIds == "0" ? string.Empty : zoneIds;
                cityId = cityId == "0" ? string.Empty : cityId;
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<dynamic> objPT = await reportsRepo.GetTicketReportData(regionid, zoneIds, cityId, fromDate, toDate, userID, rType, clientID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }
        public async Task<List<StatusModel>> GetTicketReportSummaryData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                zoneIds = zoneIds == "0" ? string.Empty : zoneIds;
                cityId = cityId == "0" ? string.Empty : cityId;
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<StatusModel> objPT = await reportsRepo.GetTicketReportSummaryData(regionid, zoneIds, cityId, fromDate, toDate, clientID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }

        public async Task<List<CallPickupModel>> GetMarkersData(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                zoneIds = zoneIds == "0" ? string.Empty : zoneIds;
                cityId = cityId == "0" ? string.Empty : cityId;
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<CallPickupModel> objPT = await reportsRepo.GetMarkersData(regionid, zoneIds, cityId, fromDate, toDate,  clientID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }

        public async Task<List<StatusModel>> GetCallPickupSummary(string regionid, string zoneIds, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                zoneIds = zoneIds == "0" ? string.Empty : zoneIds;
                cityId = cityId == "0" ? string.Empty : cityId;
                if (string.IsNullOrEmpty(fromDate))
                {
                    fromDate = DateTime.Now.ToString("dd/MM/yyyy");
                    toDate = DateTime.Now.ToString("dd/MM/yyyy");
                }
                List<StatusModel> objPT = await reportsRepo.GetTicketReportSummaryData(regionid, zoneIds, cityId, fromDate, toDate, clientID);
                return objPT;


            }
            catch (Exception ex)
            {
                string aa = ex.Message;
                return null;
            }


        }



        //SAHIL SAGHEER AKHTER Working
        public async Task<CourierFcmTokenModel> GetFcmToken(string courierId, int cityID)
        {
            try
            {

                CourierFcmTokenModel obFcm = await reportsRepo.GetFcmToken(courierId, cityID);

                return obFcm;


            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Models;
using PMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace PMS.Controllers
{
    public class TicketReportController : Controller
    {
        private readonly ICityLogic _ICityLogic;
        private readonly IZoneLogic _IZoneLogic;
        private readonly IReportsLogic reportsLogic;
        private readonly IClient _Iclient;
        public TicketReportController()
        {
            _ICityLogic = new CityLogic();
            _IZoneLogic = new BL_Zone();
            reportsLogic = new ReportsLogic();
            _Iclient = new BL_Client();
        }
        public async Task<IActionResult> TicketReportView()
        {
         
            TicketReportModel ticketReportModel = new TicketReportModel();
            var user = HttpContext.Session.Get<UserModel>("_Name");
            int[] z = { user.ZoneId };
            int[] r = { user.RegionId };
            ticketReportModel.RegionList = await _IZoneLogic.FillAssignRegions(user.UserId);
            ticketReportModel.ZoneList = await _IZoneLogic.FillAssignZones(user.UserId,r);
            ticketReportModel.ZoneList.Add(new ZoneModel { ZoneId = 0, ZoneName = "All Assigned Zones" });
            ticketReportModel.CityList = await _ICityLogic.FillAssignCitiesByZone(user.UserId, z);
            ticketReportModel.CityList.Add(new CityModel { CityId = 0, CityNameWithID = "All Assigned Cities" });
            ticketReportModel.User = user;
            return View(ticketReportModel);
        }

        [HttpGet]
        //public async Task<ActionResult> GetTicketReportData(string regionid, string zoneIDs, string cityId, string fromDate, string toDate, int rType, string clientID)
        //{
        //    var user = HttpContext.Session.Get<UserModel>("_Name");
        //    var regionids = GetZonesByRegionIds(regionid);
        //    var reportData = await reportsLogic.GetTicketReportData(regionid, zoneIDs, cityId, fromDate, toDate, user.UserId, rType, clientID);
        //    string JSONString = JsonSerializer.Serialize(reportData);
        //    return new ContentResult { Content = JSONString, ContentType = "application/json" };

        //}

        public async Task<ActionResult> GetTicketReportData(string regionid, string zoneIDs, string cityId, string fromDate, string toDate, int rType, string clientID)
        {
            var user = HttpContext.Session.Get<UserModel>("_Name");

            // Step 1: Get zones if regionid is provided and zoneIDs is null/empty
            if (string.IsNullOrEmpty(zoneIDs) && !string.IsNullOrEmpty(regionid))
            {
                var zones = await GetZoneIdsByRegionIds(regionid); // assuming it returns List<string> or similar

                // Convert to comma-separated string
                zoneIDs = string.Join(",", zones);
            }

            // Step 2: Call the main report method
            var reportData = await reportsLogic.GetTicketReportData(regionid, zoneIDs, cityId, fromDate, toDate, user.UserId, rType, clientID);

            // Step 3: Serialize and return
            string JSONString = JsonSerializer.Serialize(reportData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
        }

        [HttpGet]
        public async Task<ActionResult> GetTicketReportSummaryData(string regionid, string zoneIDs, string cityId, string fromDate, string toDate, string clientID)
        {
            var reportData = await reportsLogic.GetTicketReportSummaryData(regionid, zoneIDs, cityId, fromDate, toDate, clientID);
            string JSONString = JsonSerializer.Serialize(reportData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpGet]
        public async Task<ActionResult> GetMarkersData(string regionid, string zoneIDs, string cityId, string fromDate, string toDate, string clientID)
        {
            var reportData = await reportsLogic.GetMarkersData(regionid, zoneIDs, cityId, fromDate, toDate,  clientID);
            string JSONString = JsonSerializer.Serialize(reportData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpGet]
        public async Task<ActionResult> GetCitiesByZoneIds(string zoneids)
        {
            string[] z = {};
            if (!string.IsNullOrEmpty(zoneids))
            {
                z = (zoneids.TrimEnd(',').Split(',')).ToArray();
                z = z.Where(x => !string.IsNullOrEmpty(x)).ToArray();
            }
            int[] Zoneid = Array.ConvertAll(z, s => int.Parse(s));
            var user = HttpContext.Session.Get<UserModel>("_Name");
            List<CityModel> cityList = await _ICityLogic.FillAssignCitiesByZone(user.UserId, Zoneid);
            string JSONString  = JsonSerializer.Serialize(cityList);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
        }

        [HttpGet]
        public async Task<ActionResult> GetZonesByRegionIds(string regionids)
        {
            string[] r = { };
            if (!string.IsNullOrEmpty(regionids))
            {
                r = (regionids.TrimEnd(',').Split(',')).ToArray();
                r = r.Where(x => !string.IsNullOrEmpty(x)).ToArray();
            }
            int[] regionid = Array.ConvertAll(r, s => int.Parse(s));
            var user = HttpContext.Session.Get<UserModel>("_Name");
            List<ZoneModel> zoneList = await _IZoneLogic.FillAssignZones(user.UserId, regionid);
            string JSONString = JsonSerializer.Serialize(zoneList);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
        }

        [HttpGet]
        private async Task<List<uint>> GetZoneIdsByRegionIds(string regionids)
        {
            if (string.IsNullOrEmpty(regionids))
                return new List<uint>();

            var user = HttpContext.Session.Get<UserModel>("_Name");

            string[] regionStrings = regionids.TrimEnd(',').Split(',');
            regionStrings = regionStrings.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();

            int[] regionidInts = Array.ConvertAll(regionStrings, int.Parse);

            List<ZoneModel> zoneList = await _IZoneLogic.FillAssignZones(user.UserId, regionidInts);

            return zoneList.Select(z => z.ZoneId).ToList();  // Now returning List<uint>
        }



        [HttpGet]
        public async Task<ActionResult> GetCallPickupSummary(string regionid, string zoneid, string cityId, string fromDate, string toDate, string clientID)
        {
            try
            {
                var reportData = await reportsLogic.GetCallPickupSummary(regionid, zoneid, cityId, fromDate, toDate, clientID);
                string JSONString = JsonSerializer.Serialize(reportData);
                return new ContentResult { Content = JSONString, ContentType = "application/json" };
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        //SAHIL SAGHEER AKHTER Working
        [HttpGet]
        public async Task<ActionResult> GetMapMarkerwithCode(string cityValue, string courierid)
        {
            ClientModel objClnt = new ClientModel();
            NotificationModel model = new NotificationModel();
            objClnt.User = HttpContext.Session.Get<UserModel>("_Name");
            objClnt.CityList = await _ICityLogic.FillAssignCities(objClnt.User.UserId);
            var CityId = objClnt.CityList.Where(x => x.CityName == cityValue).Select(x => x.CityId).FirstOrDefault();
            var GetFcmTokenDetails = await reportsLogic.GetFcmToken(courierid, Convert.ToInt32(CityId));

            if (GetFcmTokenDetails != null)
            {
                NotificationModel navigatorModule = new NotificationModel();
                navigatorModule.DeviceId = GetFcmTokenDetails.FcmToken;
                navigatorModule.Title = "CurrentLocation";
                GetFcmTokenDetails.CourierCode = GetFcmTokenDetails.CourierCode.PadLeft(5, '0');
                GetFcmTokenDetails.CityID = Convert.ToString(CityId);
                GetFcmTokenDetails.CityID = GetFcmTokenDetails.CityID.PadLeft(5, '0');
                navigatorModule.Body = GetFcmTokenDetails.CourierCode + "-" + GetFcmTokenDetails.CityID;
                navigatorModule.IsAndroiodDevice = true;
                navigatorModule.ApplicationType = "ESHIP";
                string apiUrl = "https://leopardsweb.com/NotificationAPI/api/notification/send";
                string inputJson = JsonSerializer.Serialize(navigatorModule);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = System.Text.Encoding.UTF8;
                string json = client.UploadString(apiUrl, inputJson);
                string JSONStrings = System.Text.Json.JsonSerializer.Serialize(json);
                return new ContentResult { Content = JSONStrings, ContentType = "application/json" };
            }

            return new ContentResult { Content = "Location Not Found", ContentType = "application/json" };
        }

        [HttpGet]
        public async Task<ActionResult> GetClients(string CityIDs)
        {

            var Clients = await _Iclient.GetClients(CityIDs);
            string JSONString = JsonSerializer.Serialize(Clients);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
    }
}

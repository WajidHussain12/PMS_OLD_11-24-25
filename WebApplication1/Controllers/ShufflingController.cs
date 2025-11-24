using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Models;
using PMS.App_Start;
using PMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PMS.Controllers
{
    [UserAuthentication]
    public class ShufflingController : Controller
    {
        private readonly ICityLogic _ICityLogic;
        private readonly IPickupType _IPickupType;
        private readonly IShuffling _IShuffling;
        private readonly IStatus _IStatusLogic;
        private readonly IConfiguration _configuration;
        public ShufflingController(IConfiguration configuration)
        {
            _ICityLogic = new CityLogic();
            _IPickupType = new BL_PickupType();
            _IShuffling = new BL_Shuffling(configuration);
            _IStatusLogic = new BL_Status();
        }


        [HttpPost]
        public async Task<ActionResult> UploadCallPickupExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "No file uploaded" });
                }

                var user = HttpContext.Session.Get<UserModel>("_Name");

                // Excel file ko read karne ke liye EPPlus ya NPOI library use karein
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    var result = await _IShuffling.UploadCallPickupData(stream, user.UserId);

                    return Json(new
                    {
                        success = result.Success,
                        message = result.Message,
                        totalRecords = result.TotalRecords,
                        updatedRecords = result.UpdatedRecords,
                        failedRecords = result.FailedRecords
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }




        public async Task<IActionResult> Index()
        {
            CallPickupModel pickupModel = new CallPickupModel();
            var user = HttpContext.Session.Get<UserModel>("_Name");
            pickupModel.CityList = await _ICityLogic.FillAssignCities(user.UserId);
           // pickupModel.locList = await _ICityLogic.FillLocationsByCity(user.CityID);
            pickupModel.PickupTypeList = await _IPickupType.GetPickupTypeList();
            pickupModel.PickupTypeList.Add(new PickupTypeModel { id = 0, name = "All" });
            pickupModel.CourierList = await _IShuffling.GetCouriers(user.CityID);
            pickupModel.statusList = await _IStatusLogic.GetStatusList();
            pickupModel.User = user;
            return View(pickupModel);
        }
        [HttpGet]
        public async Task<ActionResult> GetCouriers(int SalecityId)
        {

            var Couriers = await _IShuffling.GetCouriers(SalecityId);
            string JSONString = JsonSerializer.Serialize(Couriers);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpGet]
        public async Task<ActionResult> GetCallPickupData(int cityId, string fromDate, string toDate, string statusID,string LocationID, int pTypeID)
        {
            var callData = await _IShuffling.GetCallPickupData(cityId, fromDate, toDate, statusID, LocationID,  pTypeID);
            string JSONString = JsonSerializer.Serialize(callData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpGet]
        public async Task<ActionResult> GetCallPickupSummary(int cityId, string fromDate, string toDate, string LocationID, int pTypeID)
        {
            var summaryData = await _IShuffling.GetCallPickupSummary(cityId, fromDate, toDate,  LocationID,  pTypeID);
            string JSONString = JsonSerializer.Serialize(summaryData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpPost]
        public async Task<ActionResult> ShuffleCourier(CallPickupModel cpmodel)
        {
            ViewBag.Title = "Shuffle Courier";

            var user = HttpContext.Session.Get<UserModel>("_Name");
            cpmodel.updated_by = user.UserId;
            string msg =   await _IShuffling.ShuffleCourier(cpmodel);

            if (!string.IsNullOrEmpty(msg))
            {
                if (msg  == "Success")
                {

                    FcmTokenModel objFcm = await _IShuffling.GetFcmToken(cpmodel.courier_id, cpmodel.req_city_id);

                    if (!string.IsNullOrEmpty(cpmodel.ClientId))
                    {
                        if (objFcm != null)
                        {
                            fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(cpmodel.id));
                        }
                    }
                    else
                    {
                        if (objFcm != null)
                        {
                            fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(cpmodel.id));
                        }

                    }
                }
            }


            return new ContentResult { Content = msg };

        }

        // OLD method
        //public string fcm(CallPickupModel cpmodel, string to, string empNo, int pID)
        //{
        //    WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
        //    tRequest.Method = "post";
        //    tRequest.Headers.Add(string.Format("Authorization: key={0}", "AAAAuFOk8Cw:APA91bFBhvMA4zdv-B5WcSP47kM9M6QnEAvha7FzBSnFNIGsSDaITXcK72nMOElXXm-5RaKTfm6kLFkiDpqTXWQylYxnO6W3UrUZlZgHql3fUC0hI_XUQJcjC2UGjkseQIzFeXnfZnaY"));
        //    tRequest.ContentType = "application/json";
        //    var payload = new
        //    {
        //        data = new
        //        {
        //            appId = 7,
        //            screenId = 0,
        //            pickupId = pID,
        //            title = "New Pickup Assigned",
        //            clientId = cpmodel.ClientId,
        //            clientName = cpmodel.ClientName,
        //            message = cpmodel.pickup_type_id == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}", //(Cash Pickup / Contact Person name -Area Name)
        //            employeeNum = empNo,
        //            to = to

        //        },
        //        to = to
        //    };

        //    string postbody = JsonSerializer.Serialize(payload).ToString();
        //    Byte[] byteArray = Encoding.UTF8.GetBytes(postbody);
        //    tRequest.ContentLength = byteArray.Length;
        //    using (Stream dataStream = tRequest.GetRequestStream())
        //    {
        //        dataStream.Write(byteArray, 0, byteArray.Length);
        //        using (WebResponse tResponse = tRequest.GetResponse())
        //        {
        //            using (Stream dataStreamResponse = tResponse.GetResponseStream())
        //            {
        //                if (dataStreamResponse != null) using (StreamReader tReader = new StreamReader(dataStreamResponse))
        //                    {
        //                        String sResponseFromServer = tReader.ReadToEnd();
        //                        return sResponseFromServer;
        //                    }
        //                else
        //                {
        //                    return "";
        //                }
        //            }
        //        }
        //    }
        //}

        public string fcm(CallPickupModel cpmodel, string to, string empNo, int pID)
        {
            try
            {
                WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
                tRequest.Method = "post";
                tRequest.Headers.Add(string.Format("Authorization: key={0}", "AAAAuFOk8Cw:APA91bFBhvMA4zdv-B5WcSP47kM9M6QnEAvha7FzBSnFNIGsSDaITXcK72nMOElXXm-5RaKTfm6kLFkiDpqTXWQylYxnO6W3UrUZlZgHql3fUC0hI_XUQJcjC2UGjkseQIzFeXnfZnaY"));
                tRequest.ContentType = "application/json";

                var payload = new
                {
                    data = new
                    {
                        appId = 7,
                        screenId = 0,
                        pickupId = pID,
                        title = "New Pickup Assigned",
                        clientId = cpmodel.ClientId,
                        clientName = cpmodel.ClientName,
                        message = cpmodel.pickup_type_id == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}",
                        employeeNum = empNo,
                        to = to
                    },
                    to = to
                };

                string postbody = JsonSerializer.Serialize(payload);
                Byte[] byteArray = Encoding.UTF8.GetBytes(postbody);
                tRequest.ContentLength = byteArray.Length;

                using (Stream dataStream = tRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    using (WebResponse tResponse = tRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = tResponse.GetResponseStream())
                        {
                            if (dataStreamResponse != null)
                            {
                                using (StreamReader tReader = new StreamReader(dataStreamResponse))
                                {
                                    return tReader.ReadToEnd();
                                }
                            }
                            return "";
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                // Log the error details
                if (ex.Response != null)
                {
                    using (var stream = ex.Response.GetResponseStream())
                    using (var reader = new StreamReader(stream))
                    {
                        string errorDetails = reader.ReadToEnd();
                        // Log errorDetails
                        return $"FCM Error: {errorDetails}";
                    }
                }
                return $"FCM Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                // Log general exception
                return $"Error: {ex.Message}";
            }
        }

        [HttpPost]
        public async Task<ActionResult> ShuffleStatus(CallPickupModel cpmodel)
        {
            ViewBag.Title = "Shuffle Status";

            var user = HttpContext.Session.Get<UserModel>("_Name");
            cpmodel.updated_by = user.UserId;
            string msg = await _IShuffling.ShuffleStatus(cpmodel);
            return new ContentResult { Content = msg };

        }
        [HttpGet]
        public async Task<ActionResult> GetCallPickupLogData(int ticketID)
        {
            var logData = await _IShuffling.GetCallPickupLogData(ticketID);
            string JSONString = JsonSerializer.Serialize(logData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }

        [HttpGet]
        public async Task<ActionResult> GetLocations(int cityId)
        {
            CallPickupModel pickupModel = new CallPickupModel();
            pickupModel.User = HttpContext.Session.Get<UserModel>("_Name");
            //pickupModel.CityList = await _ICityLogic.FillAssignCities(pickupModel.User.UserId);

            var locations = await _ICityLogic.FillLocationsByCity(cityId, pickupModel.User.UserId);
            string JSONString = JsonSerializer.Serialize(locations);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }

        #region Assignee DropDown Prepare #Nehal Ali Dated: 17/03/2013

        public async Task<JsonResult> GetAssigneeDropDown(int cityId = 0, int locationId = 0)
        {
            var assigneesDropDownList = new List<CourierModel>();

            if (cityId > 0)
            {
                var leopardsList = await _IShuffling.GetCouriers(cityId: cityId);
                string[] testValue = { "0", "Select Assignee Leopard" };

                var leopardList = leopardsList.Select(leopard => new { leopardIds = leopard.CourierId.ToString(), leopardNames = leopard.CourierNameWithID, locationIds = leopard.LocationId }).ToList();

                return Json(leopardList);
                //return Json(assigneesDropDownList);
            }
            return Json("Error");
        }

        #endregion


    }
}
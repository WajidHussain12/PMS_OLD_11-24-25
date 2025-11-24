using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Text.Json;
using System.Net;
using System.IO;
using System.Text;
using PMS.App_Start;
using PMS.Models;

namespace PMS.Controllers
{
    [UserAuthentication]
    public class OnCallController : Controller
    {
        private readonly ICityLogic _ICityLogic;
        private readonly IVehicle _IVehicleLogic;
        private readonly ISLA _ISLALogic;
        private readonly IStatus _IStatusLogic;
        private readonly ICallPickup _IonCallPickup;
        private readonly IClient _IClientLogic;
        private readonly IPickupType _IPickupType;
        public OnCallController()
        {
            _ICityLogic = new CityLogic();
            _IonCallPickup = new BL_CallPickup();
            _IVehicleLogic = new BL_Vehicle();
            _ISLALogic = new BL_SLA();
            _IClientLogic = new BL_Client();
            _IPickupType = new BL_PickupType();
            _IStatusLogic = new BL_Status();

        }
        public async Task<IActionResult> Index(int? sc,int recordId)
        {
            CallPickupModel pickupModel = new CallPickupModel();
           
            if (recordId > 0)
            {

                pickupModel =  _IonCallPickup.GetCallPickupRecordById(recordId).Result;
                pickupModel.PickupDate = Convert.ToDateTime(pickupModel.PickupDate).ToString("dd/MM/yyyy");
            
            }
            pickupModel.User = HttpContext.Session.Get<UserModel>("_Name");
            pickupModel.CityList = await _ICityLogic.FillAssignCities(pickupModel.User.UserId);
            pickupModel.vehicleList = await _IVehicleLogic.GetVehicles();
            pickupModel.SLA_List = await _ISLALogic.GetSLAList();
           



            return View(pickupModel);
        }
        [HttpGet]
        public async Task<ActionResult> GetClients(uint SalecityId)
        {

            var Clients = await _IClientLogic.GetClients(SalecityId);
            string JSONString = JsonSerializer.Serialize(Clients);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        [HttpGet]
        public async Task<ActionResult> GetCouriers(uint SalecityId)
        {

            var Couriers = await _IClientLogic.GetCouriers(SalecityId);
            string JSONString = JsonSerializer.Serialize(Couriers);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }

        [HttpGet]
        public async Task<ActionResult> CallPickupList()
        {
            var user = HttpContext.Session.Get<UserModel>("_Name");
            CallPickupModel pickupModel = new CallPickupModel();
            pickupModel.CityList = await _ICityLogic.FillAssignCities(user.UserId);
            pickupModel.PickupTypeList = await _IPickupType.GetPickupTypeList();
            pickupModel.statusList = await _IStatusLogic.GetStatusList();
            pickupModel.User = user;
            return View(pickupModel);

         

        }
        [HttpGet]
        public async Task<ActionResult> GetCallPickupData(int cityId,string fromDate,string toDate,int pickupTypeId,int statusID)
        {
            var callData = await _IonCallPickup.GetCallPickupData(cityId, fromDate, toDate, pickupTypeId, statusID);
            string JSONString = JsonSerializer.Serialize(callData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
      

        [HttpPost]
        public async Task<ActionResult> SavePickupOnCall(CallPickupModel cpmodel)
        {
            ViewBag.Title = "Save Call Pickup";

       
            var user = HttpContext.Session.Get<UserModel>("_Name");
            cpmodel.created_by = user.UserId;

            string msg = await _IonCallPickup.SaveCallPickup(cpmodel);

            if (!string.IsNullOrEmpty(msg))
            {
                if (msg.Split('|')[0]== "Success")
                {


                    if (!string.IsNullOrEmpty(cpmodel.courier_id))
                    {

                    FcmTokenModel objFcm = await _IonCallPickup.GetFcmToken(cpmodel.courier_id, cpmodel.req_city_id);

                    if (!string.IsNullOrEmpty(cpmodel.ClientId))
                    {
                        if (objFcm != null)
                        {
                            fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(msg.Split('|')[1]));
                        }
                    }
                    else
                    {
                        if (objFcm!=null)
                        {
                            fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(msg.Split('|')[1]));
                        }
                       
                    }

                    }
                }
            }
            return new ContentResult { Content = msg };

        }

        // Old Method comment on 17 July 2025

        //public string fcm(CallPickupModel cpmodel,string to, string empNo,int pID)
        //{
        //    WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
        //    tRequest.Method = "post";
        //    tRequest.Headers.Add(string.Format("Authorization: key={0}", "AAAAuFOk8Cw:APA91bFBhvMA4zdv-B5WcSP47kM9M6QnEAvha7FzBSnFNIGsSDaITXcK72nMOElXXm-5RaKTfm6kLFkiDpqTXWQylYxnO6W3UrUZlZgHql3fUC0hI_XUQJcjC2UGjkseQIzFeXnfZnaY"));
        //    tRequest.ContentType = "application/json";
        //    var payload = new
        //    {
        //        data = new
        //        {
        //                appId  = 7,
        //                screenId = 0,
        //                pickupId= pID,
        //                title= "New Pickup Assigned",
        //                clientId= cpmodel.ClientId,
        //                clientName= cpmodel.ClientName,
        //                message= cpmodel.pickup_type_id ==1? $"{cpmodel.ClientId} - {cpmodel.ClientName}": $"{cpmodel.CP_Name}", //(Cash Pickup / Contact Person name -Area Name)
        //                employeeNum= empNo,
        //                to = to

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





        [HttpGet]
        public async Task<ActionResult> GetEcomClients(uint SalecityId)
        {

            var Clients = await _IClientLogic.GetEcomClients(SalecityId);
            string JSONString = JsonSerializer.Serialize(Clients);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }





    }
}
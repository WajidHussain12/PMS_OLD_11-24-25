using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Models;
using Newtonsoft.Json;
using PMS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PMS.Controllers.Apis
{
    [EnableCors("MyPolicy")]
    [ApiController]
    [Route("api/[controller]/[Action]")]
    public class ServiceController : ControllerBase
    {
        private readonly ICallPickup _IonCallPickup;
        public ServiceController()
        {
            _IonCallPickup = new BL_CallPickup();
        }
        [EnableCors("MyPolicy")]
        [HttpPost]
        [Produces("application/json")]
        public async Task<APIResponse> CreatePickup([FromBody] CallPickupModel cpmodel)
        {
            try
            {
                cpmodel.start_time = TimeSpan.Parse(cpmodel.p_start_time);
                cpmodel.end_time = TimeSpan.Parse(cpmodel.p_end_time);

                string returnMessage = "";
                cpmodel.created_by = 130;
                cpmodel.CourierLocationID = cpmodel.pick_city_id;

                string result = await _IonCallPickup.SaveCallPickup(cpmodel);

                if (!string.IsNullOrEmpty(result))
                {

                    if (result.Split('|')[0] == "Success")
                    {
                        returnMessage = "PICKUP REQUEST SUBMITTED. YOUR TICKET ID: " + result.Split('|')[1];
                        if (!string.IsNullOrEmpty(cpmodel.courier_id))
                        {

                            FcmTokenModel objFcm = await _IonCallPickup.GetFcmToken(cpmodel.courier_id, cpmodel.req_city_id);

                            if (!string.IsNullOrEmpty(cpmodel.ClientId))
                            {
                                if (objFcm != null)
                                {
                                    fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(result.Split('|')[1]));
                                }
                            }
                            else
                            {
                                if (objFcm != null)
                                {
                                    fcm(cpmodel, objFcm.Token, objFcm.EmpNo, Convert.ToInt32(result.Split('|')[1]));
                                }

                            }

                        }

                        var boops = await _IonCallPickup.GetZoneWiseBOOPS(cpmodel.pick_city_id, 6, 38);

                        if (boops != null)
                        {
                            try
                            {
                                var subject = $"Notification Pickup id#{result.Split('|')[1]} KARACHI";
                                var html = $@"Dear <b>{cpmodel.CP_Name}</b>,<br>A
                                          Ticket #<b>{result.Split('|')[1]}</b> has been generated against <b>PICKUP</b> request and will be processed at the earliest. Please contact us on 021-111-300-786 for any further Help.
                                          <br></br>
                                          <h2 style='text-align:center;'>Pickup Details</h2>
                                          <br>
                                          <table style='width: 100%;' border='2' cellpadding='10'>
                                            <thead>
                                                <tr>
                                                    <th>Origin</th>
                                                    <th>Shipper</th>
                                                    <th>Shipper Contact</th>
                                                    <th>Shipper Address</th>
                                                    <th>Content</th>
                                                    <th>Comments</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td style='text-align: center;'>{boops.CityName}</td>
                                                    <td style='text-align: center;'>{cpmodel.CP_Name}</td>
                                                    <td style='text-align: center;'>{cpmodel.CP_Cell}</td>
                                                    <td style='text-align: center;'>{cpmodel.Address}</td>
                                                    <td style='text-align: center;'>{cpmodel.CP_Email}</td>
                                                    <td style='text-align: center;'>{cpmodel.current_remarks}</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <br><br>
                                        <p><img src='cid:Email' height='80'></p>";

                                string bcc = boops.BCCEmails;

                                AlternateView alternateViewHtml = AlternateView.CreateAlternateViewFromString(html, null, MediaTypeNames.Text.Html);
                                LinkedResource picture = new LinkedResource("wwwroot/Images/250x179.png", MediaTypeNames.Image.Jpeg);
                                picture.ContentId = "Email";
                                alternateViewHtml.LinkedResources.Add(picture);
                                await ServiceHelper.SendEmail(boops.ZMEmail.ToString(), html, subject, ccemails: bcc, alternateViewHtml: alternateViewHtml);


                                await ServiceHelper.SendSMS(cpmodel, "http://172.16.0.10", result.Split('|')[1]);


                            }
                            catch (Exception ex)
                            {

                            }


                        }
                    }
                    else
                    {
                        returnMessage = "Unable to process your request at this time";
                    }
                }
                else
                {
                    returnMessage = "Something went wrong";
                }

                return new APIResponse { Status = 200, Message = returnMessage };
            }
            catch (Exception ex)
            {
                return new APIResponse { Status = 200, Message = ex.Message };
            }

        }


        // OLD Method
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

        //    string postbody = System.Text.Json.JsonSerializer.Serialize(payload).ToString();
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

                //string postbody = JsonSerializer.Serialize(payload);
                string postbody = System.Text.Json.JsonSerializer.Serialize(payload).ToString();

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



    }
}

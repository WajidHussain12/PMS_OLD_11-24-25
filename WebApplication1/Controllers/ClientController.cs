using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Text.Json;
using PMS.App_Start;
using PMS.Models;

namespace PMS.Controllers
{
    [UserAuthentication]
    public class ClientController : Controller
    {
        private readonly ICityLogic _ICityLogic;
        private readonly IClient _IClientLogic;
        private readonly IVehicle _IVehicleLogic;
        public ClientController()
        {
            _ICityLogic = new CityLogic();
            _IClientLogic = new BL_Client();
            _IVehicleLogic = new BL_Vehicle();

        }
        public async Task<ActionResult> Index()
        {
            ClientModel objClnt = new ClientModel();
            objClnt.User = HttpContext.Session.Get<UserModel>("_Name");
            objClnt.CityList = await _ICityLogic.FillAssignCities(objClnt.User.UserId);
            objClnt.vehicleList = await _IVehicleLogic.GetVehicles();
            objClnt.CouriersList = await _IClientLogic.GetCouriers(Convert.ToUInt32( objClnt.User.CityID));
            objClnt.IsScheduleActive = true;
            return View(objClnt);
        }
        public async Task<ActionResult> RegularPickupList()
        {
            ClientModel objClnt = new ClientModel();
            objClnt.User = HttpContext.Session.Get<UserModel>("_Name");
            objClnt.CityList = await _ICityLogic.FillAssignCities(objClnt.User.UserId);
            return View(objClnt);
        }
        [HttpGet]
        public async Task<ActionResult> GetRegularPickupList(int cityId)
        {
            var clientData = await _IClientLogic.GetRegularPickupList(cityId);
            string JSONString = JsonSerializer.Serialize(clientData);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }

        [HttpGet]
        public async Task<ActionResult> GetClientInfo(uint cityID,string clntID,int recordID)
        
        {
           
            var clients = await _IClientLogic.GetClientInfo(cityID, clntID, recordID);
            string JSONString = JsonSerializer.Serialize(clients);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
          
        }
        [HttpGet]
        public async Task<ActionResult> GetClientCalendarInfo(int tranID)
        {

            var clientCalendar = await _IClientLogic.GetClientCalendarInfo(tranID);
            string JSONString = JsonSerializer.Serialize(clientCalendar);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
        
        [HttpGet]
        public async Task<ActionResult> GetCouriers(uint SalecityId)
        {

            var Couriers = await _IClientLogic.GetCouriers(SalecityId);
            string JSONString = JsonSerializer.Serialize(Couriers);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };

        }
       
        [HttpPost]
        public async Task<ActionResult> SaveClient(ClientModel cmodel)
        {
            ViewBag.Title = "Save New Client";

            var user = HttpContext.Session.Get<UserModel>("_Name");
            cmodel.CreatedBy = user.UserId;
            string msg = await _IClientLogic.AddClient(cmodel);
            return new ContentResult { Content = msg };
            
        }




        // ============================================
        // ⭐ NEW: Ecom Client Info Endpoint
        // ============================================

        /// <summary>
        /// Get Ecom Client Information from KYC Database
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetEcomClientInfo(uint cityID, string clntID, int recordID)
        {
            var clientInfo = await _IClientLogic.GetEcomClientInfo(cityID, clntID, recordID);
            string JSONString = JsonSerializer.Serialize(clientInfo);
            return new ContentResult { Content = JSONString, ContentType = "application/json" };
        }







    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Models;
using Microsoft.AspNetCore.Http;
using PMS.Models;
using PMS.App_Start;

namespace WebApplication1.Controllers
{
    [UserAuthentication]
    public class LoginController : Controller
    {
        const string SessionName = "_Name";
        private readonly ILoginLogic _ILoginLog;
        // GET: Login
        private readonly IConfiguration _configuration;
        public LoginController()
        {
            _ILoginLog = new BL_Login();



        }
        public ActionResult Index()
        {
            ViewBag.Msg = "";
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Index(UserModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Msg = "";
                model = await _ILoginLog.Login(model);
                if (model != null)
                {
                    // Requires SessionExtensions from sample download.
                    if (HttpContext.Session.Get<UserModel>(SessionName) == default)
                    {
                        HttpContext.Session.Set<UserModel>(SessionName, model);
                    }

                    return RedirectToAction("Index", new { controller = "Home", area = "" });
                }
                else
                {
                    ViewBag.Msg = "Invalid Username or Password";
                }
            }
            return View();
        }
        public async Task<ActionResult> Logout()
        {
            try
            {
                HttpContext.Session.Rem<string>(SessionName);
                //  RemoveCookie(".AdventureWorks.Session");

                return RedirectToAction("Index", new { controller = "Login", area = "" });
                // return Json(new { result = msg, url = Url.Action("Index", "Login", new { area = "" }) });
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index", new { controller = "Home", area = "" });
                // return Json(new { result = ex.ToString(), url = Url.Action("Index", "Login", new { area = "" }) });
            }
        }
        public ActionResult ChangePassword()
        {
            ChangePasswordModel changePasswordModel = new ChangePasswordModel();
            UserModel u = HttpContext.Session.Get<UserModel>("_Name");
            changePasswordModel.UserId = u.UserId;
            changePasswordModel.UserName = u.UserName;
            return View(changePasswordModel);
        }

        [HttpPost]
        public async Task<ActionResult> SaveNewPassword(ChangePasswordModel pass)
        {
            

            if (pass.CurrentPassword != null)
            {
                bool checkpass  = await _ILoginLog.CheckCurrentPassword(pass, Cryptography.Encrypt(pass.CurrentPassword));

              

                if (checkpass)
                {
                    pass.NewPassword = Cryptography.Encrypt(pass.NewPassword);

                    string msg = await _ILoginLog.SaveNewPassword(pass);
                    return new ContentResult { Content = msg };
                  
                }
                return new ContentResult { Content = "Wrong current password" };
                 
            }
            else
            {
                pass.NewPassword = Cryptography.Encrypt(pass.NewPassword);
                string rs = await _ILoginLog.SaveNewPassword(pass);
                return new ContentResult { Content = rs };
              
            }
        }
    }
}
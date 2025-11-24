using BusinessLogic;
using IBusinessLogic;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Models;
using PMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.App_Start
{
    public class UserAuthentication : ActionFilterAttribute
    {
        private ILoginLogic _ILoginLog;

        public UserAuthentication()
        {
            _ILoginLog = new BL_Login();
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            string currentAction = filterContext.HttpContext.GetRouteValue("action").ToString();
            string currentController = filterContext.HttpContext.GetRouteValue("controller").ToString();

            List<string> IgnoreControllers = new List<string> {
                "Login","Home","Service"
                };

            if (!IgnoreControllers.Contains(currentController))
            {
                if (filterContext.HttpContext.Session.Get<UserModel>("_Name") == null)
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                    {
                        {"controller", "Login"},
                        {"action", "Index"}
                    });
                }
                else
                {
                    // UserModel u = (UserModel)filterContext.HttpContext.Session.Get<UserModel>("_Name");

                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}

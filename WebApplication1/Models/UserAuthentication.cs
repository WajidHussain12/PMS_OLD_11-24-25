

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Models;
using System.Collections.Generic;


namespace  WebApplication1.Models

{
    public class UserAuthentication : ActionFilterAttribute
    {
        private BL_Login _ILoginLog;

        public UserAuthentication()
        {
            _ILoginLog = new BL_Login();
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            var rd = filterContext.HttpContext.Request.RequestContext.RouteData;
            string currentArea = filterContext.RouteData.DataTokens["area"] as string;//rd.Values["area"] as string;
            string currentAction = rd.GetRequiredString("action");
            string currentController = rd.GetRequiredString("controller");

            List<string> IgnoreControllers = new List<string> {
                "Login"
                };

            if (!IgnoreControllers.Contains(currentController))
            {
                if (filterContext.HttpContext.Session[GConst.USER_DETAIL] == null)
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                    {
                        {"area", ""},
                        {"controller", "Login"},
                        {"action", "Index"}
                    });
                }
                else
                {
                   UserModel u = (UserModel)filterContext.HttpContext.Session[GConst.USER_DETAIL];
                    

                  bool  gr = _ILoginLog.CheckStaleSession(u.UserId).Result;
                   
                    if (!gr)
                    {
                        filterContext.HttpContext.Session[GConst.USER_DETAIL] = null;
                        filterContext.HttpContext.Session.Abandon();
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                                                                {
                                                                    {"area", ""},
                                                                    {"controller", "Login"},
                                                                    {"action", "Index"}
                                                                });
                    }
                }
            }
            

            base.OnActionExecuting(filterContext);
        }

    }
}
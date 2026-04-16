using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        // GET: Admin/Base
        public string[] GetUserIdFromTicket()
        {
            // Get the cookie from the request
            HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];

            if (authCookie != null)
            {
                FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                var userData = authTicket.UserData.Split(',');
                var userId = userData[0];  // objData.Id (user ID)
                var roleId = userData.Length > 1 ? userData[1] : string.Empty;
                return userData; 
            }

            return null;
        }

    }
}
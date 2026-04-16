using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly IDashboardService _dashboardService;

        // Constructor injection of the UserService
        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: Admin/Home
        [Authorize]
        public ActionResult Dashboard()
        {
            DashboardModel objData = new DashboardModel();
            var role = GetUserIdFromTicket()[1];
            var user = GetUserIdFromTicket()[0];           
            var roleid = Convert.ToInt32(role);
            var userid = Convert.ToInt32(user);
            ViewBag.role = roleid;
            objData = _dashboardService.GetDashboardDetail(roleid, userid);            
            return View(objData);
        }
    }
}
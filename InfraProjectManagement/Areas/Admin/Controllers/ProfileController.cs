using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class ProfileController : BaseController
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        public ActionResult Updateprofile()
        {
            var userId = GetUserIdFromTicket()[0];
            var id = new ProfileUpdateModel { Id = Convert.ToInt32(userId) };
            var model= _userService.GetProfileDetails(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult Updateprofile(ProfileUpdateModel userModel)
        {
            try
            {
                var status = _userService.UpdateProfile(userModel);

                if (status ==  Convert.ToInt32(Enums.MessageStatus.Success))
                {

                    TempData["Message"] = "Profile details updated.successfully.";
                    return RedirectToAction("Dashboard", "Dashboard");
                }
                
            }
            catch (Exception)
            {

                throw;
            }

            return View(userModel);
        }


    }
}
using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class LoginController : BaseController
    {
        private readonly IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }
        public ActionResult Login()
        {
            LoginModel model = new LoginModel();
            return View(model);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Login(LoginModel model)
        {

            if (ModelState.IsValid)
            {
                var objData = _userService.AuthenticateUser(model.Username, model.Password);
                if (objData != null)
                {
                    if (!objData.IsStatus)
                    {
                        ViewData["LoginError"] = "Your account is inactive. Please contact your administrator.";
                        return View(model);
                    }
                    FormsAuthentication.SetAuthCookie(model.Username, true);
                    var username = objData.FirstName + " " + objData.LastName;
                    var authTicket = new FormsAuthenticationTicket(Convert.ToInt32(objData.Id), username, DateTime.Now, DateTime.Now.AddDays(30), false, objData.Id.ToString()+","+ objData.Role.ToString(), "/");
                    HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(authTicket));
                    Response.Cookies.Add(cookie);
                    return RedirectToAction("Dashboard", "Dashboard");
                }
                else
                {
                    ViewData["LoginError"] = "Invalid username or password.";
                    return View(model);
                }
            }

            return View(model);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Login");
        }

        public ActionResult ChangePassword()
        {

            var userId = GetUserIdFromTicket()[0];
            var model = new ChangePasswordModel { UserId = Convert.ToInt32(userId) };
            return View(model);
        }



        [HttpPost]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {

            if (model.Password == model.NewPassword)
            {
                ModelState.AddModelError("NewPassword", "The new password cannot be the same as the current password.");
                return View(model);
            }
            try
            {

                var status = _userService.UpdatePassword(model);
                if (status == Convert.ToInt32(Enums.MessageStatus.Success))
                {

                    return RedirectToAction("Login", "Login");
                }
                else if (status == Convert.ToInt32(Enums.MessageStatus.SamePassword))
                {
                    ModelState.AddModelError("NewPassword", "The new password cannot be the same as the old password.");
                    return View(model);
                }
                else if (status == Convert.ToInt32(Enums.MessageStatus.NotMatchPassword))
                {
                    ModelState.AddModelError("Password", "The old password is does not exist.");
                    return View(model);
                }
               
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Password", ex.Message);
                return View(model);
            }

            return View(model);
        }


    }
}
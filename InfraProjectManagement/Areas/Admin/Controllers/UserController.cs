using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.IO;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class UserController : BaseController
    {
        private readonly IUserService _userService;

        // Constructor injection of the UserService
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Admin/User
        [Authorize]
        public ActionResult Index()
        {
            var role = GetUserIdFromTicket()[1];
            if (role != null && Convert.ToInt32(role) == Convert.ToInt32(Enums.Roles.Admin) ||
                  role != null && Convert.ToInt32(role) == Convert.ToInt32(Enums.Roles.Manager))
            {

                var objData = _userService.GetAllUsers();
                var userId = GetUserIdFromTicket()[0];
                ViewBag.UserId = userId;
                return View(objData);
            }
            return RedirectToAction("Login", "Login");
        }
        [Authorize]
        public ActionResult Create(int id = 0)
        {
            var role = GetUserIdFromTicket()[1];
            if (role != null && Convert.ToInt32(role) == Convert.ToInt32(Enums.Roles.Admin) ||
                  role != null && Convert.ToInt32(role) == Convert.ToInt32(Enums.Roles.Manager))
            {
                ViewBag.Button = id == 0 ? "Save" : "Update";
                UserModel model = new UserModel();
                if (id > 0)
                {
                    var objData = _userService.GetUserById(id);
                    return View(objData);

                }
                model.IsStatus = true;
                model.Country = "India";
                return View(model);
            }
            return RedirectToAction("Login", "Login");

        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(UserModel model, int[] existingDocumentIds)
        {
            ViewBag.Button = model.Id == 0 ? "Save" : "Update";

            var photoFile = Request.Files["Photo"];
            if (photoFile != null && photoFile.ContentLength > 0)
            {
                // Save the photo to a specific path
                var photoPath = Path.Combine(Server.MapPath("~/UploadedFiles/Images"), photoFile.FileName);
                photoFile.SaveAs(photoPath);
                model.FileName = "/UploadedFiles/Images/" + photoFile.FileName;
            }


            var documentFiles = Request.Files.GetMultiple("documents[]");

            try
            {
                if (model.Id > 0)
                {
                    var isUpdated = _userService.EditUser(model);
                    if (isUpdated > 0)
                    {
                        if (existingDocumentIds == null)
                        {
                            _userService.RemoveAllDocument(model.Id);
                        }
                        if (existingDocumentIds != null && existingDocumentIds.Length > 0)
                        {
                            _userService.RemoveDocument(model.Id, existingDocumentIds);
                        }
                        foreach (var documentFile in documentFiles)
                        {
                            if (documentFile != null && documentFile.ContentLength > 0)
                            {
                                DocumentModel documentModel = new DocumentModel();
                                // Save document to a specific path
                                var documentPath = Path.Combine(Server.MapPath("~/UploadedFiles/Documents"), documentFile.FileName);
                                documentFile.SaveAs(documentPath);
                                documentModel.UserId = isUpdated;
                                documentModel.DocumentPath = "/UploadedFiles/Documents/" + documentFile.FileName; ;
                                documentModel.DcoumentName = documentFile.FileName;
                                _userService.SaveDocument(documentModel);
                            }
                        }
                        TempData["Message"] = "Employee details updated successfully";

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while updating the user.");
                    }
                }
                else
                {
                    var isCreated = _userService.CreateUser(model);
                    if (isCreated > 0)
                    {

                        foreach (var documentFile in documentFiles)
                        {
                            if (documentFile != null && documentFile.ContentLength > 0)
                            {
                                DocumentModel documentModel = new DocumentModel();
                                // Save document to a specific path
                                var documentPath = Path.Combine(Server.MapPath("~/UploadedFiles/Documents"), documentFile.FileName);
                                documentFile.SaveAs(documentPath);
                                documentModel.UserId = isCreated;
                                documentModel.DocumentPath = "/UploadedFiles/Documents/" + documentFile.FileName; ;
                                documentModel.DcoumentName = documentFile.FileName;
                                _userService.SaveDocument(documentModel);
                            }
                        }
                        TempData["Message"] = "Employee created successfully";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while creating the user.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred: " + ex.Message);
            }
            return View(model);

        }

        public ActionResult Delete(int id)
        {
            var isDeleted = _userService.DeleteUser(id);
            if (isDeleted)
            {
                TempData["Message"] = "Employee deleted successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Employee deletion failed.";
            return RedirectToAction("Index");
        }


    }
}
using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class VendorController : Controller
    {
        private readonly IVendorService _vendorService;

        // Constructor injection of the UserService
        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        // GET: Admin/Vendor
        [Authorize]
        public ActionResult Index()
        {
            var objData = _vendorService.GetAllVendors();
            return View(objData);
        }

        [Authorize]
        public ActionResult Create(int id = 0)
        {
            ViewBag.Button = id == 0 ? "Save" : "Update";
            VendorModel model = new VendorModel();
            if (id > 0)
            {
                var objData = _vendorService.GetVendorById(id);
                return View(objData);

            }
            model.Country = "India";
            model.IsStatus = true;
            return View(model);

        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(VendorModel model, int[] existingDocumentIds)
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
                    var isUpdated = _vendorService.EditVendor(model);
                    if (isUpdated > 0)
                    {
                        if (existingDocumentIds == null)
                        {
                            _vendorService.RemoveAllDocument(model.Id);
                        }
                        if (existingDocumentIds != null && existingDocumentIds.Length > 0)
                        {
                            _vendorService.RemoveDocument(model.Id, existingDocumentIds);
                        }
                        foreach (var documentFile in documentFiles)
                        {
                            if (documentFile != null && documentFile.ContentLength > 0)
                            {
                                VendorDocumentModel documentModel = new VendorDocumentModel();
                                // Save document to a specific path
                                var documentPath = Path.Combine(Server.MapPath("~/UploadedFiles/Documents"), documentFile.FileName);
                                documentFile.SaveAs(documentPath);
                                documentModel.VendorId = isUpdated;
                                documentModel.DocumentPath = "/UploadedFiles/Documents/" + documentFile.FileName; ;
                                documentModel.DcoumentName = documentFile.FileName;
                                _vendorService.SaveDocument(documentModel);
                            }
                        }
                        TempData["Message"] = "Vendor details updated successfully.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while updating the user.");
                    }
                }
                else
                {
                    var isCreated = _vendorService.CreateVendor(model);
                    if (isCreated > 0)
                    {

                        foreach (var documentFile in documentFiles)
                        {
                            if (documentFile != null && documentFile.ContentLength > 0)
                            {
                                VendorDocumentModel documentModel = new VendorDocumentModel();
                                // Save document to a specific path
                                var documentPath = Path.Combine(Server.MapPath("~/UploadedFiles/Documents"), documentFile.FileName);
                                documentFile.SaveAs(documentPath);
                                documentModel.VendorId = isCreated;
                                documentModel.DocumentPath = "/UploadedFiles/Documents/" + documentFile.FileName; ;
                                documentModel.DcoumentName = documentFile.FileName;
                                _vendorService.SaveDocument(documentModel);
                            }
                        }
                        TempData["Message"] = "Project details create successfully.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while creating the vendor.");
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
            var isDeleted = _vendorService.DeleteVendor(id);
            if (isDeleted)
            {
                TempData["Message"] = "Vendor deleted successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Vendor deletion failed.";
            return RedirectToAction("Index");
        }
    }
}
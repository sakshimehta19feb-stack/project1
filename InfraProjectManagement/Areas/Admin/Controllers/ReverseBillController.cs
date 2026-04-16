using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class ReverseBillController : BaseController
    {

        private readonly IProjectService _projectService;

        public ReverseBillController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public ActionResult Index()
        {
            var user = GetUserIdFromTicket()[0];
            var userid = Convert.ToInt32(user);
            var projectAssignments = _projectService.ProjectListByUser(userid);
            var projectList = new SelectList(projectAssignments, "Id", "ProjectName");
            ViewBag.ProjectList = projectList;
            return View();
        }

        public ActionResult GetProjectData(int projectId)
        {
            var user = GetUserIdFromTicket()[0];
            var userid = Convert.ToInt32(user);
            var projectData = _projectService.GetProjectDataByProjectId(projectId, userid); 

            
            var result = new
            {
                totalRecords = projectData.Count(),
                filteredRecords = projectData.Count(),
                data = projectData
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ReverseBillIndex(int transId)
        {
            var objDataList = _projectService.BillList(transId);
            return View("ReverseBillIndex", objDataList);

        }

        public ActionResult UploadBill(int id = 0)
        {
            ViewBag.Button = id == 0 ? "Save Bill" : "Update Bill";
            var user = GetUserIdFromTicket()[0];
            var userid = Convert.ToInt32(user);
            ReverseBillModel model = new ReverseBillModel();
            model.UserId = userid;
            model.TransactionId = Convert.ToInt32(Request.QueryString["transId"]);
            model.ProjectId = Convert.ToInt32(Request.QueryString["pid"]);
            return View(model);
        }

        [HttpPost]
        public ActionResult UploadBill(ReverseBillModel model)
        {

            var photoFile = Request.Files["Image"];
            if (photoFile != null && photoFile.ContentLength > 0)
            {
                // Save the photo to a specific path
                var photoPath = Path.Combine(Server.MapPath("~/UploadedFiles/Images"), photoFile.FileName);
                photoFile.SaveAs(photoPath);
                model.FileUploaded = "/UploadedFiles/Images/" + photoFile.FileName;
            }
            var status = _projectService.Add(model);
            TempData["Message"] = "Bill details updated successfully.";
            return RedirectToAction("ReverseBillIndex", "ReverseBill", new { transId = model.TransactionId,pid=model.ProjectId });
         
        }

        public ActionResult ViewBill()
        {
            VoucherLog objList = new VoucherLog();
            objList.VoucherLogList = _projectService.GetAllUploadedBill();
            return View("ViewBill",objList);
        }

        [HttpPost]
        public ActionResult UpdateStatus(int transId, string status)
        {

            var objStatus = _projectService.UpdateBillStatus(transId, status);
            if (objStatus)
            {
                return Json(new { success = true, message = "Bill status updated successfully." });
            }

            return Json(new { success = false, message = "some error." });

        }


    }
}
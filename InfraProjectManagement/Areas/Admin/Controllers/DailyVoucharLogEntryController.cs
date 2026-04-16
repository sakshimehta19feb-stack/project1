using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class DailyVoucharLogEntryController : Controller
    {
        private readonly InfraProjectManagementEntities _dbcontext = new InfraProjectManagementEntities();
        // GET: Admin/DailyVoucharLogEntry
        public ActionResult Index(int projectid = 0)
        {
            if (projectid > 0)
                ViewBag.ShowMenu = true;
            var objData = _dbcontext.tbl_Transaction
                                        .Where(x => x.ProjectId == projectid).OrderBy(x => x.CreatedDate)
                                        .ToList();
            if (objData != null && objData.Count > 0)
            {

                List<VoucherLog> objList = new List<VoucherLog>();
                foreach (var voucher in objData)
                {
                    var objModel = new VoucherLog();
                    objModel.Id = voucher.Id;
                    objModel.ProjectId = projectid;
                    objModel.HeadId = voucher.HeadId;
                    objModel.Amount = voucher.Amount;
                    objModel.PaymentMode = voucher.PaymentMode;
                    objModel.Description = voucher.Description;
                    objModel.VoucherDate = voucher.VoucherDate;
                    objModel.UserId = voucher.UserId;
                    objModel.EmployeeName = voucher.UserId != null ? getEmpName(voucher.UserId.Value) : "";
                    objModel.HeadName = getHeadName(voucher.HeadId.Value);
                    objModel.TrasactionType = voucher.TransactionType;
                    objModel.ProjectName = getProjectName(voucher.ProjectId.Value);
                    objModel.VendorName = voucher.HeadId == Convert.ToInt32(Enums.PaymentHead.Vendor) ? getVendorName(voucher.VendorId.Value):"";
                    objList.Add(objModel);
                }

                decimal totalCredit = objList.Where(v => v.TrasactionType.ToLower() == "cr").Sum(v => v.Amount.Value);
                decimal totalDebit = objList.Where(v => v.TrasactionType.ToLower() == "dr").Sum(v => v.Amount.Value);
                decimal balance = totalCredit - totalDebit;

                var objVocherModel = new VoucherLog();
                objVocherModel.VoucherLogList = objList;
                objVocherModel.totalDebit = totalDebit;
                objVocherModel.totalCredit = totalCredit;
                objVocherModel.balance = balance;


                return View(objVocherModel);
            }
            return View(new VoucherLog());
        }
        public ActionResult Create(int projectid = 0, int vid = 0)
        {
            ViewBag.ShowMenu = false;

            var getallHead = _dbcontext.tbl_Heads.ToList();
            var headList = new SelectList(getallHead, "Id", "HeadName");
            ViewBag.HeadList = headList;

            var getallVendor = _dbcontext.tbl_Vendor.Where(x=>!x.IsDeleted && x.IsStatus).ToList();
            var vendorList = new SelectList(getallVendor, "Id", "Name");
            ViewBag.VendorList = vendorList;

            var getAllProject = _dbcontext.tbl_Project.Where(x => !x.IsDeleted && x.IsStatus.Value).ToList();
            var projectList = new SelectList(getAllProject, "Id", "Name");
            ViewBag.ProjectList = projectList;


            var getassignedEmpIds = _dbcontext.tbl_Project_Assigned
                                    .Where(x => x.ProjectId == projectid)
                                    .Select(x => x.UserId)
                                    .ToList();


            var objAssignedEmployeeList = _dbcontext.tbl_User
                                          .Where(x => getassignedEmpIds.Contains(x.Id))
                                          .ToList();


            var users = objAssignedEmployeeList.Select(user => new UserModel
            {
                Id = user.Id,
                FullName = user.FirstName + " " + user.LastName

            }).ToList();
            var employeeList = new SelectList(users, "Id", "FullName");
            ViewBag.EmployeeList = employeeList;
            VoucherLog objmodel = new VoucherLog();
            if (vid > 0)
            {
                var objData = _dbcontext.tbl_Transaction
                                          .Where(x => x.Id == vid).FirstOrDefault();
                if (objData != null)
                {
                    objmodel = new VoucherLog();
                    objmodel.Id = objData.Id;
                    objmodel.VoucherDate = objData.VoucherDate;
                    objmodel.ProjectId = objData.ProjectId;
                    objmodel.UserId = objData.UserId;
                    objmodel.Amount = objData.Amount;
                    objmodel.Description = objData.Description;
                    objmodel.HeadId = objData.HeadId;
                    objmodel.PaymentMode = objData.PaymentMode;
                    return View(objmodel);
                }
            }
            objmodel.ProjectId = projectid;
            objmodel.VoucherDate = DateTime.Now;
            return View(objmodel);
        }

        [HttpPost]
        public ActionResult Create(VoucherLog objmodel)
        {
            try
            {
                if (objmodel.Id > 0)
                {
                    var voucherdata = _dbcontext.tbl_Transaction.Where(x => x.Id == objmodel.Id).FirstOrDefault();
                    voucherdata.ProjectId = objmodel.ProjectId;
                    voucherdata.UserId = objmodel.UserId;
                    voucherdata.Description = objmodel.Description;
                    voucherdata.Amount = objmodel.Amount.Value;
                    voucherdata.VoucherDate = objmodel.VoucherDate;
                    voucherdata.CreatedDate = voucherdata.CreatedDate;
                    voucherdata.CreadedBy = 1;
                    voucherdata.HeadId = objmodel.HeadId;
                    voucherdata.PaymentMode = objmodel.PaymentMode;
                    voucherdata.TransactionType = objmodel.HeadId == 1 ? "Cr" : "Dr";
                    voucherdata.IGST = objmodel.IGST;
                    voucherdata.CGST = objmodel.CGST;
                    voucherdata.BillNumber = objmodel.BillNumber;
                    voucherdata.VendorId = objmodel.VendorId;
                    _dbcontext.SaveChanges();
                }
                else
                {
                    var voucher = new tbl_Transaction();
                    
                    if (objmodel.HeadId == Convert.ToInt32(Enums.PaymentHead.Salary))
                    {
                        foreach (var salary in objmodel.EmployeeSalaries)
                        {
                            voucher.ProjectId = objmodel.ProjectId;
                            voucher.UserId = salary.EmployeeId;
                            voucher.Amount = salary.Salary;
                            voucher.VoucherDate = DateTime.Now;
                            voucher.CreatedDate = DateTime.Now;
                            voucher.CreadedBy = 1;
                            voucher.TransactionType = "Dr";
                            voucher.HeadId = objmodel.HeadId;
                            voucher.PaymentMode = objmodel.PaymentMode;
                            _dbcontext.tbl_Transaction.Add(voucher);
                            _dbcontext.SaveChanges();

                        }
                    }
                    else
                    {
                        voucher.ProjectId = objmodel.ProjectId;
                        voucher.UserId = objmodel.UserId;
                        voucher.Description = objmodel.Description;
                        voucher.Amount = objmodel.Amount.Value;
                        voucher.VoucherDate = objmodel.VoucherDate;
                        voucher.CreatedDate = DateTime.Now;
                        voucher.CreadedBy = 1;
                        voucher.HeadId = objmodel.HeadId;
                        voucher.PaymentMode = objmodel.PaymentMode;
                        voucher.TransactionType = objmodel.HeadId == 1 ? "Cr" : "Dr";
                        voucher.IGST = objmodel.IGST;
                        voucher.CGST = objmodel.CGST;
                        voucher.BillNumber = objmodel.BillNumber;
                        voucher.VendorId = objmodel.VendorId;
                        _dbcontext.tbl_Transaction.Add(voucher);
                        _dbcontext.SaveChanges();

                        if (objmodel.HeadId == Convert.ToInt32(Enums.PaymentHead.Vendor))
                        {
                            var documentFiles = Request.Files.GetMultiple("documents[]");
                            foreach (var documentFile in documentFiles)
                            {
                                if (documentFile != null && documentFile.ContentLength > 0)
                                {
                                    VendorDocumentModel documentModel = new VendorDocumentModel();
                                    // Save document to a specific path
                                    var documentPath = Path.Combine(Server.MapPath("~/UploadedFiles/Documents"), documentFile.FileName);
                                    documentFile.SaveAs(documentPath);

                                    var document = new tbl_Vendor_Document();
                                    document.DcoumentName = documentFile.FileName;
                                    document.DocumentPath = "/UploadedFiles/Documents/" + documentFile.FileName;
                                    document.ProjectId = objmodel.ProjectId;
                                    document.VendorId = objmodel.VendorId.Value;
                                    document.CreatedDate = DateTime.Now;
                                    document.CreatedBy = 1;
                                    _dbcontext.tbl_Vendor_Document.Add(document);
                                    _dbcontext.SaveChanges();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            TempData["Message"] = "Voucher details inserted successfully.";
            return RedirectToAction("Create", "DailyVoucharLogEntry", new { projectid = objmodel.ProjectId });
        }

        public ActionResult GetAllEmployeeByProject(int projectid)
        {
            var getassignedEmpIds = _dbcontext.tbl_Project_Assigned
                                    .Where(x => x.ProjectId == projectid)
                                    .Select(x => x.UserId)
                                    .ToList();

            var objAssignedEmployeeList = _dbcontext.tbl_User
                                                    .Where(x => getassignedEmpIds.Contains(x.Id))
                                                    .ToList();

            var users = objAssignedEmployeeList.Select(user => new UserModel
            {
                Id = user.Id,
                FullName = user.FirstName + " " + user.LastName

            }).ToList();

            if (users.Count > 0)
            {
                return Json(new { success = true, data = users }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = false, message = "No employees found." }, JsonRequestBehavior.AllowGet);
        }


        private string getEmpName(int Userid)
        {
            var objData = _dbcontext.tbl_User
                                       .Where(x => x.Id == Userid).FirstOrDefault();
            return objData != null ? objData.FirstName + " " + objData.LastName : "";
        }

        private string getHeadName(int HeadId)
        {
            var objData = _dbcontext.tbl_Heads
                                       .Where(x => x.Id == HeadId).FirstOrDefault();
            return objData != null ? objData.HeadName : "";
        }

        private string getProjectName(int ProjectId)
        {
            var objData = _dbcontext.tbl_Project
                                       .Where(x => x.Id == ProjectId).FirstOrDefault();
            return objData != null ? objData.Name : "";
        }

        private string getVendorName(int vendorId)
        {
            var objData = _dbcontext.tbl_Vendor
                                       .Where(x => x.Id == vendorId).FirstOrDefault();
            return objData != null ? objData.Name : "";
        }


    }
}
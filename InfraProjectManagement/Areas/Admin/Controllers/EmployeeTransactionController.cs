using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class EmployeeTransactionController : Controller
    {
        private readonly InfraProjectManagementEntities _dbcontext = new InfraProjectManagementEntities();
        // GET: Admin/EmployeeTransaction
        [Authorize]
        public ActionResult Index(int userid = 0)
        {
            if (userid > 0)
                ViewBag.ShowMenu = true;
            var objData = _dbcontext.tbl_Transaction
                                        .Where(x => x.UserId == userid).OrderByDescending(x => x.VoucherDate)
                                        .ToList();
            if (objData != null && objData.Count > 0)
            {

                List<VoucherLog> objList = new List<VoucherLog>();
                foreach (var voucher in objData)
                {
                    var objModel = new VoucherLog();
                    objModel.Id = voucher.Id;
                    objModel.Amount = voucher.Amount;
                    objModel.PaymentMode = voucher.PaymentMode;
                    objModel.Description = voucher.Description;
                    objModel.VoucherDate = voucher.VoucherDate;
                    objModel.UserId = voucher.UserId;                    
                    objModel.HeadName = getHeadName(voucher.HeadId.Value);
                    objModel.TrasactionType = voucher.TransactionType;
                    objModel.ProjectName = getProjectName(voucher.ProjectId.Value);
                    objList.Add(objModel);
                }

                decimal totalDebit = objList.Where(v => v.TrasactionType.ToLower() == "dr").Sum(v => v.Amount.Value);

                var objVocherModel = new VoucherLog();
                objVocherModel.VoucherLogList = objList;
                objVocherModel.totalDebit = totalDebit;
                objVocherModel.EmployeeName = getEmpName(userid);
                ViewBag.EmployeeName = objVocherModel.EmployeeName + " - " + "Ledger Report";
                return View(objVocherModel);
            }
            return View(new VoucherLog());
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
    }
}
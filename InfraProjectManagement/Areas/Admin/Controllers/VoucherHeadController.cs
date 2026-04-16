using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class VoucherHeadController : Controller
    {
        private readonly InfraProjectManagementEntities _dbcontext;

        public VoucherHeadController()
        {
            _dbcontext = new InfraProjectManagementEntities();
        }

        // GET: Admin/VoucherHead
        [Authorize]
        public ActionResult Index()
        {
            var voucherHeads = _dbcontext.tbl_Heads.ToList();
            return View(voucherHeads);
        }
        [Authorize]
        public ActionResult Create(int id = 0)
        {
            ViewBag.Button = id == 0 ? "Save" : "Update";

            VoucherHeadModel objData;

            if (id == 0)
            {
                objData = new VoucherHeadModel();
            }
            else
            {
                var entity = _dbcontext.tbl_Heads.Find(id);
                if (entity == null)
                {
                    TempData["ErrorMessage"] = "Voucher Head not found.";
                    return RedirectToAction("Index");
                }

                // Map entity to model
                objData = new VoucherHeadModel
                {
                    Id = entity.Id,
                    HeadName = entity.HeadName
                };
            }

            return View(objData);
        }


        // POST: Admin/VoucherHead/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create(VoucherHeadModel model)
        {
            ViewBag.Button = model.Id == 0 ? "Save" : "Update";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Check for duplicate HeadName (case insensitive)
                bool isDuplicate = _dbcontext.tbl_Heads
                    .Any(h => h.HeadName.ToLower() == model.HeadName.ToLower() && h.Id != model.Id);

                if (isDuplicate)
                {
                    ModelState.AddModelError("HeadName", "This Head Name already exists.");
                    return View(model);
                }

                if (model.Id > 0) // Update existing voucher head
                {
                    var existingRecord = _dbcontext.tbl_Heads.Find(model.Id);
                    if (existingRecord != null)
                    {
                        existingRecord.HeadName = model.HeadName;
                        _dbcontext.SaveChanges();

                        TempData["Message"] = "Voucher Head updated successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Voucher Head not found.";
                        return RedirectToAction("Index");
                    }
                }
                else // Create new voucher head
                {
                    var newRecord = new tbl_Heads
                    {
                        HeadName = model.HeadName
                    };

                    _dbcontext.tbl_Heads.Add(newRecord);
                    _dbcontext.SaveChanges();
                    TempData["Message"] = "Voucher Head created successfully!";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred: " + ex.Message);
            }

            return View(model);
        }

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID.";
                return RedirectToAction("Index");
            }

            try
            {
                var record = _dbcontext.tbl_Heads.Find(id);
                if (record != null)
                {
                    _dbcontext.tbl_Heads.Remove(record);
                    _dbcontext.SaveChanges();
                    TempData["Message"] = "Voucher Head deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Voucher Head not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}

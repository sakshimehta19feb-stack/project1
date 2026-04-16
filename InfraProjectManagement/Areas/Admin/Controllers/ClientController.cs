using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class ClientController : Controller
    {
        private InfraProjectManagementEntities _dbcontext;
        public ClientController()
        {
            _dbcontext = new InfraProjectManagementEntities();
        }
        // GET: Admin/Client
        [Authorize]
        public ActionResult Create(int projectid)
        {
            ViewBag.ShowMenu = true;
            ViewBag.Button = "Save";
            var clientModel = new ClientModel();
            var client = _dbcontext.tbl_Client.Where(x => x.ProjectId == projectid).FirstOrDefault();
            if (client == null)
            {
                clientModel.ProjectId = projectid;
                clientModel.command = "add";
                return View(clientModel);
            }

            var clientDetails = _dbcontext.tbl_Client_Employee
                                              .Where(cd => cd.ClientId == client.Id)
                                              .ToList();

            clientModel = new ClientModel
            {
                Id = client.Id,
                Name = client.Name,
                Address = client.Address,
                MobileNumber = client.MobileNumber,
                Email = client.Email,
                GSTNumber = client.GSTNumber,
                PanNumber = client.PanNumber,
                NameList = clientDetails.Select(cd => cd.Name).ToList(),
                DesignationList = clientDetails.Select(cd => cd.Designation).ToList(),
                MobileList = clientDetails.Select(cd => cd.MobileNo).ToList(),
                command = "edit"
            };
            ViewBag.Button = "Update";
            return View(clientModel);
        }

        [HttpPost]
        public ActionResult Create(ProjectAssignViewModel model)
        {
            var clientid = 0;
            var client = model.ClientModel.command == "edit" ? _dbcontext.tbl_Client.Where(x => x.ProjectId == model.ClientModel.ProjectId).FirstOrDefault() : new tbl_Client();
            clientid = model.ClientModel.command == "edit" ? client.Id : 0;
            try
            {
                client.Name = model.ClientModel.Name;
                client.Address = model.ClientModel.Address;
                client.MobileNumber = model.ClientModel.MobileNumber;
                client.Email = model.ClientModel.Email;
                client.GSTNumber = model.ClientModel.GSTNumber;
                client.PanNumber = model.ClientModel.PanNumber;
                client.CreatedDate = DateTime.Now;
                client.ProjectId = model.ClientModel.ProjectId;
                client.Address2 = model.ClientModel.AddressLine2;
                client.Country = model.ClientModel.Country;
                client.City = model.ClientModel.City;
                client.State = model.ClientModel.State;
                client.Pincode =model.ClientModel.PinCode;
                client.LandlineNumber=model.ClientModel.ContactNumber;
                if (model.ClientModel.command == "add")
                {
                    _dbcontext.tbl_Client.Add(client);
                    clientid = client.Id;
                }

                _dbcontext.SaveChanges();
            }
            catch (Exception ex)
            {

                throw;
            }

            if (model.ClientModel.NameList.Count > 0)
            {
                var _prelist = _dbcontext.tbl_Client_Employee.Where(x => x.ClientId == clientid).ToList();
                if (_prelist.Any())
                {
                    _dbcontext.tbl_Client_Employee.RemoveRange(_prelist);
                    _dbcontext.SaveChanges();
                }
            }
            for (int i = 0; i < model.ClientModel.NameList.Count; i++)
            {
                if (!string.IsNullOrEmpty(model.ClientModel.NameList[i]))
                {
                    var clientDetails = new tbl_Client_Employee
                    {
                        ClientId = clientid,
                        Name = model.ClientModel.NameList[i],
                        Designation = model.ClientModel.DesignationList[i],
                        MobileNo = model.ClientModel.MobileList[i]
                    };
                    _dbcontext.tbl_Client_Employee.Add(clientDetails);
                    _dbcontext.SaveChanges();
                }
            }
            TempData["Message"] = "Client details updated successfully";
            //ViewBag.ShowMenu = true;
            return RedirectToAction("Index","Project");
            //return RedirectToAction("Create", "Client", new { projectid = model.ProjectId });

        }
    }
}
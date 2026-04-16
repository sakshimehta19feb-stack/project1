using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;
        private InfraProjectManagementEntities _dbcontext;
        public ProjectController(IProjectService projectService, InfraProjectManagementEntities dbcontext)
        {
            _projectService = projectService;
            _dbcontext = dbcontext;
        }

        // GET: Admin/Project
        [Authorize]
        public ActionResult Index()
        {
            var objData = _projectService.GetAllProjects();
            return View(objData);
        }

        // GET: Project/Create
        [Authorize]
        public ActionResult Create(int id = 0,string activeTab = "client-tab")
        {
          

            ViewBag.Button = id == 0 ? "Save Project" : "Update Project";
            var objData = _projectService.GetProjectById(id);
            if (activeTab == "client-tab")
            {
                var client = _dbcontext.tbl_Client.Where(x => x.ProjectId == id).FirstOrDefault();
                if (client == null)
                {
                    objData.ClientModel = new ClientModel();
                    objData.ClientModel.ProjectId = id;
                    objData.ClientModel.command = "add";
                    return View(objData);
                }
            }
            return View(objData);
        }

        // POST: Project/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProjectAssignViewModel model)
        {
            try
            {
                ViewBag.Button = model.Project.Id == 0 ? "Save Project" : "Update Project";
                if (model.Project.Id > 0)
                {
                    var isUpdated = _projectService.UpdateProject(model);
                    if (isUpdated)
                    {
                        TempData["Message"] = "Project details updated successfully";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while updating the project.");
                    }
                }
                else
                {
                    var ProjectId = _projectService.AddProject(model);
                    if (ProjectId > 0)
                    {
                        TempData["Message"] = "Project details create successfully";
                        return RedirectToAction("Create", new { id = ProjectId,activeTab = "client-tab" });
                        //return RedirectToAction("Create", "Client", new { projectid = ProjectId });
                        //return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "An error occurred while creating the project.");
                    }
                    var objData = _projectService.GetProjectById(0);
                    return View(objData);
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
            var isDeleted = _projectService.Delete(id);
            if (isDeleted)
            {
                TempData["Message"] = "Project deleted successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Project deletion failed.";
            return RedirectToAction("Index");
        }

        public ActionResult ProjectInformation(int projectid)
        {
            ViewBag.ShowMenu = true;
            var objData = _projectService.GetProjectById(projectid);
            return View(objData);
        }

      
        [HttpPost]
        public ActionResult UpdateStatus(int projectId, string status)
        {

            var objStatus = _projectService.UpdateStatus(projectId, status);
            if (objStatus)
            {
                return Json(new { success = true, message = "Project status updated successfully." });
            }

            return Json(new { success = false, message = "some error." });

        }

        public ActionResult CreateClient(int projectId)
        {
            var Model = new ProjectAssignViewModel();
            //var clientModel = new ClientModel();
            var client = _dbcontext.tbl_Client.Where(x => x.ProjectId == projectId).FirstOrDefault();
            if (client == null)
            {
                Model.ClientModel = new ClientModel();
                Model.ClientModel.ProjectId = projectId;
                Model.ClientModel.command = "add";
                return View(Model);
            }
            return View(Model);
        }
    }
}
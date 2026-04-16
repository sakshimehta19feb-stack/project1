using InfraProjectManagement.Areas.Admin.Models;
using InfraProjectManagement.Areas.Admin.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Controllers
{
    public class AssignedProjectController : Controller
    {
        private IProjectService _projectService;
        private InfraProjectManagementEntities _dbcontext;

        public AssignedProjectController(IProjectService projectService, InfraProjectManagementEntities dbcontext)
        {
            _projectService = projectService;
            _dbcontext = dbcontext;
        }

        [Authorize]
        // GET: Admin/AssignedProject
        public ActionResult Create(int projectid)
        {
            var objData = _projectService.GetAllUnAssignedEmployee(projectid);
            return View(objData);
        }

        [HttpPost]
        
        public ActionResult Create(AssignProjectViewModel model)
        {
            try
            {
                int projectId = model.ProjectId;

                // Get the list of employee IDs from the form
                var assignedEmployeeIds = Request.Form["AssignedEmployees"];
                var unassignedEmployeeIds = Request.Form["UnassignedEmployees"];

                // Convert the employee IDs to integers
                var assignedEmployeeIdsList = assignedEmployeeIds != null
                                                ? assignedEmployeeIds.Split(',').Select(int.Parse).ToList()
                                                : new List<int>();

                var unassignedEmployeeIdsList = unassignedEmployeeIds != null
                                                ? unassignedEmployeeIds.Split(',').Select(int.Parse).ToList()
                                                : new List<int>();

                // Retrieve the existing assignments for the given project
                var existingAssignments = _dbcontext.tbl_Project_Assigned
                                                    .Where(pa => pa.ProjectId == projectId)
                                                    .ToList();

                // First, unassign employees who are no longer assigned to the project
                var employeesToUnassign = existingAssignments
                                          .Where(pa => !assignedEmployeeIdsList.Contains(pa.UserId))
                                          .ToList();

                foreach (var unassign in employeesToUnassign)
                {
                    _dbcontext.tbl_Project_Assigned.Remove(unassign);
                }

                // Now, assign employees who are selected to be assigned
                var employeesToAssign = assignedEmployeeIdsList
                                       .Where(id => !existingAssignments.Any(pa => pa.UserId == id))
                                       .ToList();

                foreach (var employeeId in employeesToAssign)
                {
                    _dbcontext.tbl_Project_Assigned.Add(new tbl_Project_Assigned
                    {
                        UserId = employeeId,
                        ProjectId = projectId,
                        CreatedBy=1,
                        CreatedDate=DateTime.Now
                    });
                }

                _dbcontext.SaveChanges();
                TempData["Message"] = "The project has been updated successfully.";
                return RedirectToAction("Create", "AssignedProject", new { projectid = projectId });
            }
            catch (Exception ex)
            {
                // Handle exceptions, log errors
                Console.WriteLine(ex.Message);
                return View("Error");
            }
        }
    }
}
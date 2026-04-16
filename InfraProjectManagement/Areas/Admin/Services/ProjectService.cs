using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using static InfraProjectManagement.Areas.Admin.Models.Enums;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public class ProjectService : IProjectService
    {
        private InfraProjectManagementEntities _dbcontext;
        public ProjectService(InfraProjectManagementEntities dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int AddProject(ProjectAssignViewModel objModel)
        {
            try
            {


                var project = new tbl_Project();
                project.CreatedDate = DateTime.Now;
                project.CreatedBy = 1;
                project.IsDeleted = false;
                project.IsStatus = true;
                project.Name = objModel.Project.Name;
                project.Description = objModel.Project.Description;
                project.Budget = objModel.Project.Budget;
                project.InitialAmount = objModel.Project.InitialAmount;
                project.StartDate = objModel.Project.StartDate;
                project.EndDate = objModel.Project.EndDate;
                project.Priority = objModel.Project.Priority;
                project.ProjectStatus = objModel.Project.ProjectStatus;

                _dbcontext.tbl_Project.Add(project);
                _dbcontext.SaveChanges();

                //foreach (var userId in objModel.SelectedUserIds)
                //{
                //    var projectAssigned = new tbl_Project_Assigned
                //    {
                //        ProjectId = project.Id,
                //        UserId = userId,
                //        IsDeleted = false,
                //        CreatedDate = DateTime.Now,
                //        CreatedBy = 1 // Assuming current user is admin
                //    };
                //    _dbcontext.tbl_Project_Assigned.Add(projectAssigned);
                //}

                //_dbcontext.SaveChanges();
                return project.Id;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        public bool UpdateProject(ProjectAssignViewModel objModel)
        {
            try
            {
                // Fetch the project from the database based on the ID
                var project = _dbcontext.tbl_Project
                                        .FirstOrDefault(p => p.Id == objModel.Project.Id && !p.IsDeleted);

                if (project == null)
                {
                    // If the project does not exist or is deleted, return false
                    return false;
                }

                // Update project details
                project.Name = objModel.Project.Name;
                project.Description = objModel.Project.Description;
                project.Budget = objModel.Project.Budget;
                project.InitialAmount = objModel.Project.InitialAmount;
                project.StartDate = objModel.Project.StartDate;
                project.EndDate = objModel.Project.EndDate;
                project.Priority = objModel.Project.Priority;
                project.ProjectStatus = objModel.Project.ProjectStatus;
                project.ModifiedDate = DateTime.Now;
                project.ModifiedBy = 1;
                project.CreatedDate = DateTime.Now;
                project.CreatedBy = 1;
                project.IsDeleted = false;


                _dbcontext.SaveChanges();

                // Get the list of current users assigned to the project
                //var currentAssignments = _dbcontext.tbl_Project_Assigned
                //                                    .Where(pa => pa.ProjectId == project.Id && !pa.IsDeleted)
                //                                    .ToList();

                //// Permanently remove the assignments that are no longer selected
                //var usersToRemove = currentAssignments
                //                    .Where(pa => !objModel.SelectedUserIds.Contains(pa.UserId))
                //                    .ToList();

                //foreach (var assignment in usersToRemove)
                //{
                //    // Permanently remove the user assignment
                //    _dbcontext.tbl_Project_Assigned.Remove(assignment);
                //}

                //// Add the new assignments for users that are not already assigned
                //var usersToAdd = objModel.SelectedUserIds
                //                        .Where(userId => !currentAssignments.Any(ca => ca.UserId == userId))
                //                        .ToList();

                //foreach (var userId in usersToAdd)
                //{
                //    var projectAssigned = new tbl_Project_Assigned
                //    {
                //        ProjectId = project.Id,
                //        UserId = userId,
                //        IsDeleted = false,
                //        CreatedDate = DateTime.Now,
                //        CreatedBy = 1
                //    };
                //    _dbcontext.tbl_Project_Assigned.Add(projectAssigned);
                //}

                //// Save the changes to the assignments
                //_dbcontext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (optional) and return false
                return false;
            }
        }
        // Read
        public ProjectAssignViewModel GetProjectById(int id)
        {
            var users = _dbcontext.tbl_User
                                  .Where(x => !x.IsDeleted && x.IsStatus)
                                  .ToList();

            var objModel = new ProjectAssignViewModel();

            // Create a list of SelectListItem for users
            objModel.Users = users.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = u.FirstName + " " + u.LastName
            }).ToList();

            // Initialize SelectedUserIds
            objModel.SelectedUserIds = new List<int>();
            objModel.ClientModel = new ClientModel();
            if (id > 0)
            {
                objModel.Project = new ProjectModel();
                // Get the project by id
                var project = _dbcontext.tbl_Project
                                        .FirstOrDefault(u => u.Id == id);
                var projectTotalAmountSpend = _dbcontext.tbl_Transaction.Where(x => x.ProjectId == id && x.TransactionType.ToLower() == "dr").Sum(x => (decimal?)x.Amount) ?? 0;


                if (project != null)
                {
                    objModel.Project.Id = project.Id;
                    objModel.Project.Name = project.Name;
                    objModel.Project.Description = project.Description;
                    objModel.Project.Budget = project.Budget;
                    objModel.Project.InitialAmount = project.InitialAmount;
                    objModel.Project.StartDate = project.StartDate;
                    objModel.Project.EndDate = project.EndDate;
                    objModel.Project.Priority = project.Priority;
                    objModel.Project.ProjectStatus = project.ProjectStatus;
                    objModel.Project.TotalAmountSpend = projectTotalAmountSpend;

                    _dbcontext = new InfraProjectManagementEntities();

                    var client = _dbcontext.tbl_Client.Where(x => x.ProjectId == project.Id).FirstOrDefault();

                    if (client == null)
                    {
                        objModel.ClientModel = new ClientModel();
                        objModel.ClientModel.ProjectId = id;
                        objModel.ClientModel.command = "add";
                        return objModel;
                    }
                    var clientDetails = _dbcontext.tbl_Client_Employee
                                              .Where(cd => cd.ClientId == client.Id)
                                              .ToList();

                    objModel.ClientModel = new ClientModel
                    {
                        Id = client.Id,
                        ProjectId = project.Id,
                        Name = client.Name,
                        Address = client.Address,
                        MobileNumber = client.MobileNumber,
                        Email = client.Email,
                        GSTNumber = client.GSTNumber,
                        PanNumber = client.PanNumber,
                        AddressLine2 = client.Address2,
                        City = client.City,
                        State = client.State,
                        Country = client.Country,
                        PinCode = client.Pincode,
                        ContactNumber = client.LandlineNumber,
                        NameList = clientDetails.Select(cd => cd.Name).ToList(),
                        DesignationList = clientDetails.Select(cd => cd.Designation).ToList(),
                        MobileList = clientDetails.Select(cd => cd.MobileNo).ToList(),
                        command = "edit"
                    };

                    // Retrieve the list of users associated with this project
                    //var projectUsers = _dbcontext.tbl_Project_Assigned
                    //                             .Where(pu => pu.ProjectId == project.Id)
                    //                             .Select(pu => pu.UserId)
                    //                             .ToList();

                    //// Set the selected user ids in the view model
                    //objModel.SelectedUserIds = projectUsers;

                    //// Mark the corresponding users as selected in the SelectListItems
                    //foreach (var user in objModel.Users)
                    //{
                    //    if (objModel.SelectedUserIds.Contains(int.Parse(user.Value)))
                    //    {
                    //        user.Selected = true;
                    //    }
                    //}
                }
            }

            return objModel;
        }

        public IEnumerable<ProjectModel> GetAllProjects()
        {
            var objproject = _dbcontext.tbl_Project
                                   .Where(x => !x.IsDeleted && x.IsStatus == true)
                                   .ToList();


            if (objproject != null && objproject.Count > 0)
            {

                var projects = objproject.Select(project => new ProjectModel
                {
                    Id = project.Id,
                    Name = project.Name,
                    ProjectStatusTxt = project.ProjectStatus == 1 ? "Under Proposal" : project.ProjectStatus == 2 ? "In Progress" : project.ProjectStatus == 3 ? "Completed" : "On Hold",
                    PriorityTxt = project.Priority == 1 ? "High" : project.Priority == 2 ? "Medium" : "Low",
                    StartDate = project.StartDate,
                    EndDate = project.EndDate,
                    Budget = project.Budget,
                }).ToList();

                return projects;
            }
            return new List<ProjectModel>();

        }

        public AssignProjectViewModel GetAllUnAssignedEmployee(int projectId)
        {
            try
            {
                // Initialize the view model
                var objModel = new AssignProjectViewModel();
                objModel.ProjectId = projectId;

                // Fetch the list of all users
                var allUsers = _dbcontext.tbl_User.Where(x => !x.IsDeleted && x.IsStatus).ToList();

                // Get list of employees assigned to the project
                var assignedEmployees = _dbcontext.tbl_Project_Assigned
                                                   .Where(pa => pa.ProjectId == projectId)
                                                   .Select(pa => pa.UserId)
                                                   .ToList();

                // Filter unassigned employees (users not in the assigned list)
                var unassignedEmployees = allUsers
                                          .Where(user => !assignedEmployees.Contains(user.Id))
                                          .Select(user => new UserModel
                                          {
                                              Id = user.Id,
                                              FullName = user.FirstName + " " + user.LastName
                                          })
                                          .ToList();

                // Fetch assigned employees (those linked with the project)
                var assignedEmployeesList = allUsers
                                            .Where(user => assignedEmployees.Contains(user.Id))
                                            .Select(user => new UserModel
                                            {
                                                Id = user.Id,
                                                FullName = user.FirstName + " " + user.LastName
                                            })
                                            .ToList();

                // Set the values in the view model
                objModel.UnassignedEmployees = unassignedEmployees;
                objModel.AssignedEmployees = assignedEmployeesList;

                return objModel;
            }
            catch (Exception ex)
            {
                // Handle any exception here (optional logging)
                Console.WriteLine(ex.Message);
            }

            return new AssignProjectViewModel(); // In case of error
        }

        public bool UpdateStatus(int projectId, string status)
        {
            try
            {
                var project = _dbcontext.tbl_Project.Find(projectId);
                project.ProjectStatus = Convert.ToInt32(status);
                _dbcontext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }


        public bool Delete(int id)
        {
            try
            {
                var user = _dbcontext.tbl_Project.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    user.IsDeleted = true;
                    _dbcontext.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return false;
        }

        public IEnumerable<ProjectAssignmentModel> ProjectListByUser(int userid)
        {
            var projectAssignments = (from project in _dbcontext.tbl_Project
                                      join assigned in _dbcontext.tbl_Project_Assigned
                                      on project.Id equals assigned.ProjectId
                                      where assigned.UserId == userid
                                      select new ProjectAssignmentModel
                                      {
                                          ProjectName = project.Name,
                                          Id = project.Id
                                      }).ToList();

            return projectAssignments;



        }

        public List<VoucherLog> GetProjectDataByProjectId(int projectId, int userid)
        {
            // Fetch data for the project based on the projectId
            var data = _dbcontext.tbl_Transaction.Where(t => t.ProjectId == projectId && t.UserId == userid).ToList();
            var projectname = _dbcontext.tbl_Project.FirstOrDefault(x => x.Id == projectId).Name;
            return data.Select(task => new VoucherLog
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                ProjectName = projectname,
                Amount = task.Amount,
                Description = task.Description,
                VoucherDateTxt = task.VoucherDate.Value.ToString("dd-MM-yyyy"),
                HeadName = getHeadName(task.HeadId.Value),
                PaymentMode = task.PaymentMode,
                TrasactionType = "Cr",
                BillAmount = getBillAmount(task.Id),
                BillStatus = getBillStatus(task.Id),
                BillDebitAmount = getBillDebitAmount(task.Id)
            }).ToList();
        }

        public List<ReverseBillModel> BillList(int transId)
        {
            List<ReverseBillModel> objList = new List<ReverseBillModel>();

            var objData = _dbcontext.tbl_ReverseBill.Where(x => x.TransactionId == transId).ToList();
            if (objData.Count > 0)
            {
                foreach (var obj in objData)
                {
                    var objModel = new ReverseBillModel();
                    objModel.Id = obj.Id;
                    objModel.TransactionId = transId;
                    objModel.ProjectId = obj.ProjectId;
                    objModel.UserId = obj.UserId;
                    objModel.Amount = obj.Amount;
                    objModel.SubmittedDate = obj.SubmittedDate;
                    objModel.BillStatus = obj.IsApprove == (int)PaymentStatus.Approved ? "Approved"
                                                            : obj.IsApprove == (int)PaymentStatus.SubmittedforApproval
                                                             ? "Submitted for Approval" : "Rejected";
                    objModel.IsApprove = obj.IsApprove;
                    objModel.FileUploaded = obj.FileUpploaded;
                    objList.Add(objModel);
                }
                return objList;

            }
            return new List<ReverseBillModel>();
        }

        public bool Add(ReverseBillModel objModel)
        {
            try
            {

                var objdata = new tbl_ReverseBill();
                objdata.TransactionId = objModel.TransactionId;
                objdata.ProjectId = objModel.ProjectId;
                objdata.UserId = objModel.UserId;
                objdata.Amount = objModel.Amount;
                objdata.SubmittedDate = DateTime.Now;
                objdata.FileUpploaded = objModel.FileUploaded;
                objdata.Description = objModel.Description;
                objdata.IsApprove = (int)PaymentStatus.SubmittedforApproval;

                _dbcontext.tbl_ReverseBill.Add(objdata);
                _dbcontext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public List<VoucherLog> GetAllUploadedBill()
        {
            var result = _dbcontext.tbl_Transaction
          .Join(_dbcontext.tbl_ReverseBill,
              t => t.Id,
              r => r.TransactionId,
              (t, r) => new
              {
                  t.Id,
                  r.UserId,
                  t.ProjectId,
                  t.Amount,
                  t.Description,
                  t.VoucherDate,
                  t.HeadId,
                  t.PaymentMode,
                  r.IsApprove,
                  BillAmount = r.Amount.Value
              })
          .AsEnumerable() // Moves execution to memory (LINQ to Objects)
          .GroupBy(x => x.Id) // Grouping by transaction ID
          .Select(g =>
          {
              var first = g.First(); // Take the first record for non-aggregated fields
              return new VoucherLog
              {
                  Id = first.Id,
                  UserName = _dbcontext.tbl_User.Where(u => u.Id == first.UserId).Select(u => u.UserName).FirstOrDefault(),
                  ProjectId = first.ProjectId,
                  ProjectName = getProjectName(first.ProjectId ?? 0),
                  Amount = first.Amount, // Keep Amount from the first record
                  Description = first.Description,
                  VoucherDateTxt = first.VoucherDate?.ToString("dd-MM-yyyy") ?? "",
                  HeadName = getHeadName(first.HeadId ?? 0),
                  PaymentMode = first.PaymentMode,
                  TrasactionType = "Cr",
                  BillAmount = getBillAmount(first.Id), // Sum BillAmount for grouped transactions
                  BillStatus = first.IsApprove.Value // Keep BillStatus from the first record
              };
          })
          .ToList();
            return result;

        }


        public bool UpdateBillStatus(int transId, string status)
        {
            try
            {
                var project = _dbcontext.tbl_ReverseBill.Find(transId);
                project.IsApprove = Convert.ToInt32(status);
                _dbcontext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        private string getHeadName(int HeadId)
        {
            var objData = _dbcontext.tbl_Heads
                                       .Where(x => x.Id == HeadId).FirstOrDefault();
            return objData != null ? objData.HeadName : "";
        }
        private decimal? getBillAmount(long transId)
        {
            var objData = _dbcontext.tbl_ReverseBill
                                       .Where(x => x.TransactionId == transId && x.IsApprove != 1).Sum(x => x.Amount);
            return objData ?? 0;
        }

        private decimal? getBillDebitAmount(long transId)
        {
            var objData = _dbcontext.tbl_ReverseBill
                                       .Where(x => x.TransactionId == transId && x.IsApprove == 1).Sum(x => x.Amount);
            return objData ?? 0;
        }

        private int getBillStatus(int transId)
        {
            var objData = _dbcontext.tbl_ReverseBill
                                       .FirstOrDefault(x => x.TransactionId == transId)?.IsApprove;
            return objData ?? 0;
        }

        private string getProjectName(int? projectId)
        {
            var objData = _dbcontext.tbl_Project
                                       .Where(x => x.Id == projectId).FirstOrDefault();
            return objData != null ? objData.Name : "";
        }

    }
}
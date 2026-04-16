using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public class DashboardService : IDashboardService
    {
        InfraProjectManagementEntities _dbContext = new InfraProjectManagementEntities();
        public DashboardService(InfraProjectManagementEntities dbcontext)
        {
            _dbContext = dbcontext;
        }

        public DashboardModel GetDashboardDetail(int roleid = 0, int userid = 0)
        {
            var model = new DashboardModel();
            if (roleid == Convert.ToInt32(Enums.Roles.OfficeStaff) || roleid == Convert.ToInt32(Enums.Roles.Labour))
            {
                model = new DashboardModel
                {

                    TotalProjects = _dbContext.tbl_Project_Assigned.Count(x => x.UserId == userid),
                    TotalCreditAmount = _dbContext.tbl_Transaction.Where(x => x.UserId == userid).Sum(v => v.Amount.Value) -
                    _dbContext.tbl_ReverseBill.Where(y => y.UserId == userid && y.IsApprove == 1).Sum(v => v.Amount.Value)
                };
                return model;
            }

            model = new DashboardModel
            {
                TotalUsers = _dbContext.tbl_User.Count(x => !x.IsDeleted),
                TotalProjects = _dbContext.tbl_Project.Count(x => !x.IsDeleted),
                InProgressProjects = _dbContext.tbl_Project.Count(x => !x.IsDeleted && x.ProjectStatus == 2),
                CompletedProjects = _dbContext.tbl_Project.Count(x => !x.IsDeleted && x.ProjectStatus == 3)
            };

            return model;
        }
    }
}
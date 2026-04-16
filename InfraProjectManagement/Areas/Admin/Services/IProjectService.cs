using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public interface IProjectService
    {
        int AddProject(ProjectAssignViewModel project);
        bool UpdateProject(ProjectAssignViewModel project);
        ProjectAssignViewModel GetProjectById(int id);
        IEnumerable<ProjectModel> GetAllProjects();

        AssignProjectViewModel GetAllUnAssignedEmployee(int projectId);

        bool UpdateStatus(int projectId, string status);
        bool Delete(int id);

        IEnumerable<ProjectAssignmentModel> ProjectListByUser(int userid);

        List<VoucherLog> GetProjectDataByProjectId(int projectId,int userid);

        List<ReverseBillModel> BillList(int transId);

        bool Add(ReverseBillModel bill);
        List<VoucherLog> GetAllUploadedBill();

        bool UpdateBillStatus(int transId, string status);
    }
}
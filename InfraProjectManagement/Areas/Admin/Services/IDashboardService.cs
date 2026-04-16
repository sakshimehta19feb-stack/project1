using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public interface IDashboardService
    {
        DashboardModel GetDashboardDetail(int roleid,int userid);
    }
}

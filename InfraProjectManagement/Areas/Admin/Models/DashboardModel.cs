using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class DashboardModel
    {
        public int TotalUsers { get; set; }
        public int TotalProjects { get; set; }
        public int InProgressProjects { get; set; }
        public int CompletedProjects { get; set; }
        public decimal? TotalCreditAmount { get; set; }

    }
}
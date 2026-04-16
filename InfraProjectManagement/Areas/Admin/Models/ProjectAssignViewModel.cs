using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ProjectAssignViewModel
    {
        public ProjectModel Project { get; set; }
        public List<SelectListItem> Users { get; set; } 
        public List<int> SelectedUserIds { get; set; } 

        public ClientModel ClientModel { get; set; }

    }
}
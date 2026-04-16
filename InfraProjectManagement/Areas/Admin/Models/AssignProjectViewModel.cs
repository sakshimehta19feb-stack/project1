using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class AssignProjectViewModel
    {
        public int ProjectId { get; set; }
        public List<int> SelectedEmployeeIds { get; set; }
        public IEnumerable<UserModel> Employees { get; set; }

        public List<UserModel> UnassignedEmployees { get; set; }

        [Required(ErrorMessage = "At least one employee must be assigned.")]
        public List<UserModel> AssignedEmployees { get; set; }
    }
}
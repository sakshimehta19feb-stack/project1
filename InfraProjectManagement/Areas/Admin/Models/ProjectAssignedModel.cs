using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ProjectAssignedModel
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
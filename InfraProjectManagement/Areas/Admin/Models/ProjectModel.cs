using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ProjectModel
    {
        public int Id { get; set; }
        
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public decimal? Budget { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public decimal? InitialAmount { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public int ProjectStatus { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public int Priority { get; set; }

        public string ProjectStatusTxt { get; set; }
        public string PriorityTxt { get; set; }

        public decimal? TotalAmountSpend { get; set; }


    }
}
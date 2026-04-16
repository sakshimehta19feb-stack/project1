using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class NomineeModel
    {
        [Required(ErrorMessage = "This field is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string ContactNo { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Relation { get; set; }
    }
}
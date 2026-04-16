using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class VoucherHeadModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "This field is required.")]

        public string HeadName { get; set; }
    }
}
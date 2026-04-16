using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ClientModel
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string MobileNumber { get; set; }
        public string GSTNumber { get; set; }
        public string PanNumber { get; set; }
       
        public string Email { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }

        public List<string> NameList { get; set; } = new List<string>(); // List of Name entries
        public List<string> DesignationList { get; set; } = new List<string>(); // List of Designations
        public List<string> MobileList { get; set; } = new List<string>(); // List of Mobile Numbers

        public string command {  get; set; }

        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string PinCode { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Country { get; set; }
        public string AddressLine2 { get; set; }

        public string ContactNumber { get; set; }

    }
}
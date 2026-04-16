using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class VendorModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Name { get; set; }
        public string Type { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Gender { get; set; }
        public string Phone { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }

        public string Url { get; set; }
        public int Cost { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string BankName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string AccountNumber { get; set; }
        public string Comments { get; set; }
        public bool IsStatus { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }

        public string FileName { get; set; }

        public List<VendorDocumentModel> Documents { get; set; }

        public string Photo { get; set; }
        public string AdharNumber { get; set; }
        public string PanNumber { get; set; }
        public bool IsDeleted { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string IFCCode { get; set; }

        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string State { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string PinCode { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Country { get; set; }
        public string AddressLine2 { get; set; }

    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Dob { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "This field is required.")]

        public string Phone { get; set; }

        public string Email { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string DateOfJoining { get; set; }


        public string FileName { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password should be at least 6 characters")]
        public string Password { get; set; }

        public bool IsStatus { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedBy { get; set; }

        public Nullable<DateTime> ModifiedDate { get; set; }

        public Nullable<int> ModifiedBy { get; set; }

        public string Experience { get; set; }
        public string AdharNumber { get; set; }
        public string PanNumber { get; set; }
        public DateTime? DateOfRelieving { get; set; }
        public string ProbationPeriod { get; set; }

        public string FullName { get; set; }
        public NomineeModel nomineeModel { get; set; }
        public BankDetailModel bankDetailModel { get; set; }

        public List<DocumentModel> Documents { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int? Role { get; set; }

        public string RoleTxt { get; set; }

        public string upi { get; set; }
        public bool dailywages { get; set; }

        public string Address2 { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string City { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string State { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int? Pincode { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Country { get; set; }

        public IEnumerable<UserModel> userModels { get; set; }
    }

    public class ProfileUpdateModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string LastName { get; set; }


        public string Gender { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Address { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string PanNumber { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "This field is required.")]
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

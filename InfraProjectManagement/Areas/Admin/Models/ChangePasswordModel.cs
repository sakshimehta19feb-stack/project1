using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ChangePasswordModel
    {
        [Required(ErrorMessage = "This field is required.")]
        public string Password { get; set; }

        // New password field
        [Required(ErrorMessage = "This field is required.")]
        [StringLength(100, ErrorMessage = "Password should be at least {2} characters long.", MinimumLength = 6)]
        public string NewPassword { get; set; }

        // Confirm password field
        [Required(ErrorMessage = "This field is required.")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        // Add a property for UserId
        public int UserId { get; set; }
    }
}
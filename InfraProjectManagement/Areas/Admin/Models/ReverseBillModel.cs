using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class ReverseBillModel
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public int ProjectId { get; set; }
        public int TransactionId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid amount")]
        public decimal? Amount { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string FileUploaded { get; set; }
        public int? IsApprove { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Description { get; set; }
        public string BillStatus { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class VoucherLog
    {
        public long Id { get; set; }
        //[Required(ErrorMessage = "This field is required.")]
        public int? UserId { get; set; }

        public int? ProjectId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public decimal? Amount { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public DateTime? VoucherDate { get; set; }

        public string EmployeeName { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int? HeadId { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public int? VendorId { get; set; }

        public string HeadName { get; set; }
        public string TrasactionType { get; set; }
        public string ProjectName { get; set; }

        public string UserName { get; set; }

        public string VendorName { get; set; }

        public decimal totalCredit { get; set; }
        public decimal totalDebit { get; set; }
        public decimal balance { get; set; }
        public List<VoucherLog> VoucherLogList { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string PaymentMode { get; set; }
        public string IGST { get; set; }
        public string CGST { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string BillNumber { get; set; }

        public List<EmployeeSalaryModel> EmployeeSalaries { get; set; }

        public List<VendorDocumentModel> Documents { get; set; }

        public string VoucherDateTxt { get; set; }
        public decimal? BillAmount { get; set; }

        public decimal? BillDebitAmount { get; set; }

        public int BillStatus { get; set; }
        public int rid { get; set; }

    }

    public class EmployeeSalaryModel
    {
        public int EmployeeId { get; set; }
        public decimal Salary { get; set; }
    }

  
}
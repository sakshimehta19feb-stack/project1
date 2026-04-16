using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class BankDetailModel
    {
       
        public string AccountNumber { get; set; }
       
        public string BankName { get; set; }
      
        public string IFSCCode { get; set; }
        public string UPINumber { get; set; }
    }
}
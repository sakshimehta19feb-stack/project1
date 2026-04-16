using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class DocumentModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DcoumentName { get; set; }
        public string DocumentPath { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Models
{
    public class Enums
    {
        public enum PaymentHead
        {

            Advance = 1,
            Imprest = 2,
            Petty = 3,
            Misc = 1002,
            Salary = 1003,
            Diesal = 1004,
            Food = 1005,
            Rent = 1006,
            Bill = 1007,
            Vendor = 2002
        }

        public enum MessageStatus
        {
            Error = 0,
            Success = 1,
            SamePassword = 2,
            NotMatchPassword = 3,
            DoesNotExist = 4,
            Exist = 5

        }

        public enum Roles
        {
            Admin = 1,
            Manager = 2,
            OfficeStaff = 3,
            Labour = 4

        }

        public enum ProjectStatus
        {
            UnderProposal =1,
            InProgress=2,
            Completed=3,
            OnHold=4
        }

        public enum PaymentStatus
        {
            Approved = 1,
            SubmittedforApproval = 2,
            NotApproved = 3,
           
        }
    }
}
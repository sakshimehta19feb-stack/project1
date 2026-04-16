using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public interface IVendorService
    {
        IEnumerable<VendorModel> GetAllVendors();

        int CreateVendor(VendorModel model);

        VendorModel GetVendorById(int id);
        int EditVendor(VendorModel model);

        bool SaveDocument(VendorDocumentModel model);

        bool RemoveAllDocument(int vendorid);

        bool DeleteVendor(int id);

        bool RemoveDocument(int vendorid, int[] existingDocumentIds);

    }
}

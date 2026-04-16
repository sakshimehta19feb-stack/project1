using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public class VendorService : IVendorService

    {
        InfraProjectManagementEntities _dbcontext = new InfraProjectManagementEntities();
        public VendorService(InfraProjectManagementEntities dbcontext)
        {
            _dbcontext = dbcontext;
        }

        // Get all users
        public IEnumerable<VendorModel> GetAllVendors()
        {
            // Fetch the list of users where IsDeleted is false and IsStatus is true
            var objvendor = _dbcontext.tbl_Vendor
                                    .Where(x => !x.IsDeleted && x.IsStatus)
                                    .ToList();


            if (objvendor != null && objvendor.Count > 0)
            {

                var vendors = objvendor.Select(vendor => new VendorModel
                {
                    Id = vendor.Id,
                    Name = vendor.Name,
                    Gender = vendor.Gender,
                    Phone = vendor.Phone,
                    Email = vendor.Email,
                    BankName = vendor.BankName,
                    AccountNumber = vendor.AccountNumber,
                    IsStatus = vendor.IsStatus,
                    IsDeleted = vendor.IsDeleted,
                    CreatedDate = vendor.CreatedDate,
                    FileName = vendor.Photo
                }).ToList();

                return vendors;
            }

            // Return an empty list if no users match the criteria
            return new List<VendorModel>();
        }

        // Create a new user
        public int CreateVendor(VendorModel model)
        {
            using (var transaction = _dbcontext.Database.BeginTransaction())
            {
                try
                {
                    // Save user
                    var vendor = new tbl_Vendor
                    {

                        Name = model.Name,
                        Gender = model.Gender,
                        Phone = model.Phone,
                        Email = model.Email,
                        Address = model.Address,
                        IsStatus = model.IsStatus,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                        CreatedBy = 1,
                        AdharNumber = model.AdharNumber,
                        PanNumber = model.PanNumber,
                        Photo = model.FileName,
                        BankName = model.BankName,
                        IFCCode = model.IFCCode,
                        AccountNumber = model.AccountNumber,
                        Address2 = model.AddressLine2,
                        City = model.City,
                        State = model.State,
                        County = model.Country,
                        Pincode = model.PinCode

                    };

                    _dbcontext.tbl_Vendor.Add(vendor);
                    _dbcontext.SaveChanges();
                    transaction.Commit();

                    return vendor.Id;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction in case of an error
                    transaction.Rollback();
                    return 0;
                }
            }
        }

        public VendorModel GetVendorById(int id)
        {
            VendorModel model = new VendorModel();
            var vendor = _dbcontext.tbl_Vendor.Where(u => u.Id == id).FirstOrDefault();
            model.Id = vendor.Id;
            model.Name = vendor.Name;
            model.Gender = vendor.Gender;
            model.Phone = vendor.Phone.ToString();
            model.Email = vendor.Email;
            model.Address = vendor.Address;
            model.FileName = vendor.Photo;
            model.IsStatus = vendor.IsStatus;
            model.CreatedDate = vendor.CreatedDate;
            model.AdharNumber = vendor.AdharNumber;
            model.PanNumber = vendor.PanNumber;
            model.BankName = vendor.BankName;
            model.IFCCode = vendor.IFCCode;
            model.AccountNumber = vendor.AccountNumber;
            model.AddressLine2 = vendor.Address2;
            model.State = vendor.State;
            model.Country = vendor.County;
            model.City = vendor.City;
            model.PinCode = vendor.Pincode;

            var Documents = _dbcontext.tbl_Vendor_Document.Where(u => u.VendorId == id).ToList();
            if (Documents.Count > 0)
            {
                model.Documents = Documents.Select(document => new VendorDocumentModel
                {
                    Id = document.Id,
                    VendorId = document.VendorId,
                    DcoumentName = document.DcoumentName,
                    DocumentPath = document.DocumentPath

                }).ToList();
            }
            else
            {
                model.Documents = new List<VendorDocumentModel>();
            }

            return model;
        }

        // Edit an existing user
        public int EditVendor(VendorModel model)
        {
            try
            {
                var vendor = _dbcontext.tbl_Vendor.Where(u => u.Id == model.Id).FirstOrDefault();
                if (vendor == null)
                {
                    return 0;
                }

                // Update the user details
                vendor.Name = model.Name;
                vendor.Gender = model.Gender;
                vendor.Phone = model.Phone;
                vendor.Email = model.Email;
                vendor.Address = model.Address;
                vendor.IsStatus = model.IsStatus;
                vendor.AdharNumber = model.AdharNumber;
                vendor.PanNumber = model.PanNumber;
                vendor.Photo = model.FileName;
                vendor.BankName = model.BankName;
                vendor.IFCCode = model.IFCCode;
                vendor.AccountNumber = model.AccountNumber;
                vendor.ModifiedDate = DateTime.Now;
                vendor.Address2 = model.AddressLine2;
                vendor.City = model.City;
                vendor.State = model.State;
                vendor.County = model.Country;
                vendor.Pincode = model.PinCode;
                _dbcontext.Entry(vendor).State = EntityState.Modified;
                _dbcontext.SaveChanges();

                return vendor.Id;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }


        public bool SaveDocument(VendorDocumentModel model)
        {
            try
            {
                var document = new tbl_Vendor_Document();
                document.DcoumentName = model.DcoumentName;
                document.DocumentPath = model.DocumentPath;
                document.VendorId = model.VendorId;
                document.CreatedDate = DateTime.Now;
                document.CreatedBy = 1;
                _dbcontext.tbl_Vendor_Document.Add(document);
                _dbcontext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error creating user: {ex.Message}");
                return false;
            }
        }

        public bool RemoveAllDocument(int vendorid)
        {
            try
            {
                var documents = _dbcontext.tbl_Vendor_Document.Where(u => u.VendorId == vendorid).ToList();

                if (documents.Any())
                {
                    // Remove each document
                    _dbcontext.tbl_Vendor_Document.RemoveRange(documents);
                    _dbcontext.SaveChanges();
                    return true;
                }

                // No documents found for the user
                return false;
            }
            catch (Exception ex)
            {
                // Log the error (you can use a logger instead of Console)
                Console.Error.WriteLine($"Error removing documents: {ex.Message}");
                return false;
            }
        }

        // Delete a user
        public bool DeleteVendor(int id)
        {
            try
            {
                var vendor = _dbcontext.tbl_Vendor.FirstOrDefault(u => u.Id == id);
                if (vendor != null)
                {
                    vendor.IsDeleted = true;
                    _dbcontext.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return false;
        }

        public bool RemoveDocument(int vendorid, int[] existingDocumentIds)
        {
            try
            {
                var userDocuments = _dbcontext.tbl_Vendor_Document
                                              .Where(doc => doc.VendorId == vendorid)
                                              .Select(doc => doc.Id)
                                              .ToArray();

                var filteredDocumentIds = existingDocumentIds
                                          .Where(id => userDocuments.Contains(id)) // Retain only documents that belong to the user
                                          .ToArray();

                var documentsToDelete = existingDocumentIds
                                        .Except(filteredDocumentIds)  // Get documents that are not in the filtered list
                                        .ToArray();

                foreach (var docId in documentsToDelete)
                {
                    var documentToDelete = _dbcontext.tbl_Vendor_Document
                                                     .FirstOrDefault(doc => doc.Id == docId);

                    if (documentToDelete != null)
                    {
                        _dbcontext.tbl_Vendor_Document.Remove(documentToDelete);
                    }
                }

                // Save changes to the database
                _dbcontext.SaveChanges();

                return true; // Return true if operation is successful
            }
            catch (Exception ex)
            {
                // Log the error (you can use a logger instead of Console)
                Console.Error.WriteLine($"Error removing documents: {ex.Message}");
                return false;
            }
        }
    }
}
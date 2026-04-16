using InfraProjectManagement.Areas.Admin.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Xml.Linq;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public class UserService : IUserService
    {
        InfraProjectManagementEntities _dbcontext = new InfraProjectManagementEntities();
        public UserService(InfraProjectManagementEntities dbcontext)
        {
            _dbcontext = dbcontext;
        }

        // Get all users
        public IEnumerable<UserModel> GetAllUsers()
        {
            // Fetch the list of users where IsDeleted is false and IsStatus is true
            var objuser = _dbcontext.tbl_User
                                    .Where(x => !x.IsDeleted)
                                    .ToList();


            if (objuser != null && objuser.Count > 0)
            {

                var users = objuser.Select(user => new UserModel
                {
                    Id = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    UserName = user.UserName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Dob = user.Dob,
                    Gender = user.Gender,
                    Phone = user.Phone,
                    Email = user.Email,
                    DateOfJoining = user.DateOfJoining,
                    IsStatus = user.IsStatus,
                    IsDeleted = user.IsDeleted,
                    CreatedDate = user.CreatedDate,
                    RoleTxt = GetRole(user.RoleId.Value),
                    FileName = user.Photo,
                    upi = _dbcontext.tbl_Employee_Bank.Where(s => s.UserId == user.Id).FirstOrDefault()?.UPINumber

                }).ToList();

                return users;
            }

            // Return an empty list if no users match the criteria
            return new List<UserModel>();
        }

        // Get user by ID
        public UserModel GetUserById(int id)
        {
            UserModel model = new UserModel();
            var user = _dbcontext.tbl_User.FirstOrDefault(u => u.Id == id);
            model.Id = user.Id;
            model.UserName = user.UserName;
            model.FirstName = user.FirstName;
            model.LastName = user.LastName;
            model.Dob = user.Dob;
            model.Gender = user.Gender;
            model.Phone = user.Phone;
            model.Email = user.Email;
            model.Address = user.Address;
            model.DateOfJoining = user.DateOfJoining;
            model.FileName = user.Photo;
            model.Password = user.Password;
            model.IsStatus = user.IsStatus;
            model.CreatedDate = user.CreatedDate;
            model.AdharNumber = user.AdharNumber;
            model.PanNumber = user.PanNumber;
            model.Experience = user.Experience;
            model.ProbationPeriod = user.ProbationPeriod;
            model.DateOfJoining = user.DateOfJoining;
            model.Role = user.RoleId;
            model.dailywages = user.DailyWages != null && user.DailyWages.HasValue ? user.DailyWages.Value : false;
            model.Address2 = user.Address2;
            model.City = user.City;
            model.State = user.State;
            model.Pincode = user.Pincode;
            model.Country = user.Country;
            var nomineeModel = _dbcontext.tbl_Nominee.FirstOrDefault(u => u.UserId == id);
            if (nomineeModel != null)
            {
                model.nomineeModel = new NomineeModel
                {
                    Name = nomineeModel.Name,
                    Relation = nomineeModel.Relation,
                    ContactNo = nomineeModel.ContactNo
                };
            }
            var bankDetailModel = _dbcontext.tbl_Employee_Bank.FirstOrDefault(u => u.UserId == id);
            if (bankDetailModel != null)
            {
                model.bankDetailModel = new BankDetailModel
                {
                    BankName = bankDetailModel.BankName,
                    IFSCCode = bankDetailModel.IFCCode,
                    AccountNumber = bankDetailModel.AccountNumber,
                    UPINumber = bankDetailModel.UPINumber
                };
            }
            var Documents = _dbcontext.tbl_Employee_Document.Where(u => u.UserId == id).ToList();
            if (Documents.Count > 0)
            {
                model.Documents = Documents.Select(document => new DocumentModel
                {
                    Id = document.Id,
                    UserId = document.UserId,
                    DcoumentName = document.DcoumentName,
                    DocumentPath = document.DocumentPath

                }).ToList();
            }
            else
            {
                model.Documents = new List<DocumentModel>();
            }

            return model;
        }

        // Create a new user
        public int CreateUser(UserModel model)
        {
            using (var transaction = _dbcontext.Database.BeginTransaction())
            {
                try
                {
                    // Save user
                    var user = new tbl_User
                    {
                        UserName = model.UserName,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Dob = model.Dob,
                        Gender = model.Gender,
                        Phone = model.Phone,
                        Email = model.Email,
                        Address = model.Address,
                        DateOfJoining = model.DateOfJoining,
                        Password = model.Password,
                        IsStatus = model.IsStatus,
                        CreatedDate = DateTime.Now,
                        IsDeleted = false,
                        CreatedBy = 1,
                        AdharNumber = model.AdharNumber,
                        PanNumber = model.PanNumber,
                        Experience = model.Experience,
                        ProbationPeriod = model.ProbationPeriod,
                        DateOfRelieving = model.DateOfRelieving,
                        Photo = model.FileName,
                        RoleId = model.Role,
                        DailyWages = model.dailywages,
                        Address2 = model.Address2,
                        City = model.City,
                        State = model.State,
                        Pincode = model.Pincode,
                        Country = model.Country,
                    };

                    _dbcontext.tbl_User.Add(user);
                    _dbcontext.SaveChanges();

                    // Add bank details if provided
                    if (model.bankDetailModel != null)
                    {
                        var bankDetail = new tbl_Employee_Bank
                        {
                            BankName = model.bankDetailModel.BankName,
                            IFCCode = model.bankDetailModel.IFSCCode,
                            AccountNumber = model.bankDetailModel.AccountNumber,
                            UPINumber = model.bankDetailModel.UPINumber,
                            UserId = user.Id,
                            CreatedBy = 1,
                            CreatedDate = DateTime.Now
                        };
                        _dbcontext.tbl_Employee_Bank.Add(bankDetail);
                    }

                    // Add nominee details if provided
                    if (model.nomineeModel != null && model.nomineeModel.Name != null)
                    {
                        var nomineeDetail = new tbl_Nominee
                        {
                            Name = model.nomineeModel.Name,
                            Relation = model.nomineeModel.Relation,
                            ContactNo = model.nomineeModel.ContactNo,
                            UserId = user.Id,
                            CreatedBy = 1,
                            CreatedDate = DateTime.Now
                        };
                        _dbcontext.tbl_Nominee.Add(nomineeDetail);
                    }

                    // Save changes and commit transaction
                    _dbcontext.SaveChanges();
                    transaction.Commit();

                    return user.Id;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction in case of an error
                    transaction.Rollback();
                    return 0;
                }
            }
        }

        // Edit an existing user
        public int EditUser(UserModel model)
        {
            using (var transaction = _dbcontext.Database.BeginTransaction())
            {
                try
                {
                    // Find the existing user record
                    //var user = _dbcontext.tbl_User.FirstOrDefault(u => u.Id == model.Id);
                    var user = _dbcontext.tbl_User.Where(u => u.Id == model.Id).FirstOrDefault();
                    if (user == null)
                    {
                        // User not found, return 0
                        return 0;
                    }
                    var pwd = user.Password;
                    // Update the user details
                    user.UserName = model.UserName;
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Dob = model.Dob;
                    user.Gender = model.Gender;
                    user.Phone = model.Phone;
                    user.Email = model.Email;
                    user.Address = model.Address;
                    user.DateOfJoining = model.DateOfJoining;
                    user.Password = model.Password;
                    user.IsStatus = model.IsStatus;
                    user.AdharNumber = model.AdharNumber;
                    user.PanNumber = model.PanNumber;
                    user.Experience = model.Experience;
                    user.ProbationPeriod = model.ProbationPeriod;
                    user.DateOfRelieving = model.DateOfRelieving;
                    user.Password = pwd;
                    user.Photo = model.FileName;
                    user.RoleId = model.Role;
                    user.DailyWages = model.dailywages;
                    user.Address2 = model.Address2;
                    user.City = model.City;
                    user.State = model.State;
                    user.Pincode = model.Pincode;
                    user.Country = model.Country;
                    // Update the user in the database
                    _dbcontext.Entry(user).State = EntityState.Modified;

                    // Update bank details if provided
                    if (model.bankDetailModel != null)
                    {
                        var bankDetail = _dbcontext.tbl_Employee_Bank.FirstOrDefault(b => b.UserId == user.Id);
                        if (bankDetail != null)
                        {
                            // Update existing bank details
                            bankDetail.BankName = model.bankDetailModel.BankName;
                            bankDetail.IFCCode = model.bankDetailModel.IFSCCode;
                            bankDetail.AccountNumber = model.bankDetailModel.AccountNumber;
                            bankDetail.UPINumber = model.bankDetailModel.UPINumber;
                            bankDetail.ModifyBy = 1;
                            bankDetail.ModifyDate = DateTime.Now;
                            _dbcontext.Entry(bankDetail).State = EntityState.Modified;
                        }
                        else
                        {
                            // If no existing bank details found, create new ones
                            var newBankDetail = new tbl_Employee_Bank
                            {
                                BankName = model.bankDetailModel.BankName,
                                IFCCode = model.bankDetailModel.IFSCCode,
                                AccountNumber = model.bankDetailModel.AccountNumber,
                                UPINumber = model.bankDetailModel.UPINumber,
                                UserId = user.Id,
                                CreatedBy = 1,
                                CreatedDate = DateTime.Now
                            };
                            _dbcontext.tbl_Employee_Bank.Add(newBankDetail);
                        }
                    }
                    else
                    {
                        var bankDetail = _dbcontext.tbl_Employee_Bank.FirstOrDefault(b => b.UserId == user.Id);
                        if (bankDetail != null)
                        {
                            _dbcontext.tbl_Employee_Bank.Remove(bankDetail);
                        }
                    }

                    // Update nominee details if provided
                    if (model.nomineeModel != null && model.nomineeModel.Name != null)
                    {
                        var nomineeDetail = _dbcontext.tbl_Nominee.FirstOrDefault(n => n.UserId == user.Id);
                        if (nomineeDetail != null)
                        {
                            // Update existing nominee details
                            nomineeDetail.Name = model.nomineeModel.Name;
                            nomineeDetail.Relation = model.nomineeModel.Relation;
                            nomineeDetail.ContactNo = model.nomineeModel.ContactNo;
                            nomineeDetail.ModifyBy = 1;
                            nomineeDetail.ModifyDate = DateTime.Now;
                            _dbcontext.Entry(nomineeDetail).State = EntityState.Modified;
                        }
                        else
                        {
                            // If no existing nominee details found, create new ones
                            var newNomineeDetail = new tbl_Nominee
                            {
                                Name = model.nomineeModel.Name,
                                Relation = model.nomineeModel.Relation,
                                ContactNo = model.nomineeModel.ContactNo,
                                UserId = user.Id,
                                CreatedBy = 1,
                                CreatedDate = DateTime.Now
                            };
                            _dbcontext.tbl_Nominee.Add(newNomineeDetail);
                        }
                    }

                    // Save changes and commit transaction
                    _dbcontext.SaveChanges();
                    transaction.Commit();

                    return user.Id;
                }
                catch (Exception ex)
                {
                    // Log the exception (use a logger here instead of Console)
                    Console.Error.WriteLine($"Error updating user: {ex.Message}");

                    // Rollback the transaction in case of an error
                    transaction.Rollback();
                    return 0;
                }
            }
        }


        // Delete a user
        public bool DeleteUser(int id)
        {
            try
            {
                var user = _dbcontext.tbl_User.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    user.IsDeleted = true;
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

        // Authenticate user
        public UserModel AuthenticateUser(string email, string password)
        {
            var objuser = _dbcontext.tbl_User.Where(u => !u.IsDeleted && u.UserName == email && u.Password == password).FirstOrDefault();
            if (objuser == null)
            {
                return null;
            }
            UserModel objModel = new UserModel();
            objModel.Id = objuser.Id;
            objModel.UserName = objuser.UserName;
            objModel.Email = objuser.Email;
            objModel.FirstName = objuser.FirstName;
            objModel.LastName = objuser.LastName;
            objModel.IsStatus = objuser.IsStatus;
            objModel.Role = objuser.RoleId;
            return objModel;
        }

        /// <summary>
        /// Save employee documents
        /// </summary>
        /// <param name="model">DocumentModel</param>
        /// <returns>if recored save sucessfully then return true else false</returns>
        public bool SaveDocument(DocumentModel model)
        {
            try
            {
                var document = new tbl_Employee_Document();
                document.DcoumentName = model.DcoumentName;
                document.DocumentPath = model.DocumentPath;
                document.UserId = model.UserId;
                document.CreatedDate = DateTime.Now;
                document.CreatedBy = 1;
                _dbcontext.tbl_Employee_Document.Add(document);
                _dbcontext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error creating user: {ex.Message}");
                return false;
            }
        }

        public bool RemoveAllDocument(int userId)
        {
            try
            {
                var documents = _dbcontext.tbl_Employee_Document.Where(u => u.UserId == userId).ToList();

                if (documents.Any())
                {
                    // Remove each document
                    _dbcontext.tbl_Employee_Document.RemoveRange(documents);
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

        public bool RemoveDocument(int userId, int[] existingDocumentIds)
        {
            try
            {
                // Get the list of document IDs that belong to the given user from the database
                var userDocuments = _dbcontext.tbl_Employee_Document
                                              .Where(doc => doc.UserId == userId)
                                              .Select(doc => doc.Id)
                                              .ToArray();

                // Filter the existingDocumentIds to retain only those that belong to the specified user
                var filteredDocumentIds = existingDocumentIds
                                          .Where(id => userDocuments.Contains(id)) // Retain only documents that belong to the user
                                          .ToArray();

                // Get the documents that should be deleted (those that do not belong to the user)
                var documentsToDelete = existingDocumentIds
                                        .Except(filteredDocumentIds)  // Get documents that are not in the filtered list
                                        .ToArray();

                // Remove the documents that do not belong to the user (this could be your deletion logic)
                foreach (var docId in documentsToDelete)
                {
                    // Implement the logic for deleting the document here, for example:
                    var documentToDelete = _dbcontext.tbl_Employee_Document
                                                     .FirstOrDefault(doc => doc.Id == docId);

                    if (documentToDelete != null)
                    {
                        _dbcontext.tbl_Employee_Document.Remove(documentToDelete);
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

        private string GetRole(int roleid)
        {
            return _dbcontext.tbl_Role.FirstOrDefault(x => x.Id == roleid)?.Name;
        }

        public int UpdatePassword(ChangePasswordModel loginModel)
        {
            try
            {
                var user = _dbcontext.tbl_User.FirstOrDefault(u => u.Id == loginModel.UserId);

                if (user != null && user.Password != loginModel.Password)
                {
                    return Convert.ToInt32(Enums.MessageStatus.NotMatchPassword);
                }

                if (user != null && user.Password == loginModel.NewPassword)
                {
                    return Convert.ToInt32(Enums.MessageStatus.SamePassword); 
                }

                if (user != null)
                {
                    user.Password = loginModel.NewPassword;
                    _dbcontext.SaveChanges();
                    return Convert.ToInt32(Enums.MessageStatus.Success); 
                }

                return  Convert.ToInt32(Enums.MessageStatus.Error);
            }

            catch (Exception ex)
            {

                return  Convert.ToInt32(Enums.MessageStatus.Error);
            }


        }

        public int UpdateProfile(ProfileUpdateModel userModel)
        {
            try
            {
                var user = _dbcontext.tbl_User.FirstOrDefault(x => x.Id == userModel.Id);

                if (user != null)
                {
                    user.FirstName = userModel.FirstName;
                    user.LastName = userModel.LastName;
                    user.Phone = userModel.Phone;
                    user.Address = userModel.Address;
                    user.PanNumber = userModel.PanNumber;
                    user.Address2 = userModel.AddressLine2;
                    user.City = userModel.City;
                    user.State = userModel.State;
                    user.Country = userModel.Country;
                    user.Pincode = Convert.ToInt32(userModel.PinCode);
                    user.Email = userModel.Email;
                    user.Gender = userModel.Gender;
                    _dbcontext.SaveChanges();

                    return Convert.ToInt32(Enums.MessageStatus.Success);
                }
                else
                {
                    return Convert.ToInt32(Enums.MessageStatus.DoesNotExist);
                }
            }
            catch (Exception)
            {

                return Convert.ToInt32(Enums.MessageStatus.Error); 
            }
        }

        public ProfileUpdateModel GetProfileDetails(ProfileUpdateModel updateModel)
        {
            try
            {
                var getDetails = _dbcontext.tbl_User.FirstOrDefault(x => x.Id == updateModel.Id);

                if (getDetails != null)
                {
                    updateModel.Id = getDetails.Id;
                    updateModel.FirstName = getDetails.FirstName;
                    updateModel.LastName = getDetails.LastName;
                    updateModel.Phone = getDetails.Phone;
                    updateModel.PanNumber = getDetails.PanNumber;
                    updateModel.Address = getDetails.Address;
                    updateModel.AddressLine2 = getDetails.Address2;
                    updateModel.Email = getDetails.Email;
                    updateModel.City = getDetails.City;
                    updateModel.State = getDetails.State;
                    updateModel.Country = getDetails.Country;
                    updateModel.PinCode = getDetails.Pincode.ToString();
                    updateModel.Gender = getDetails.Gender;

                };

                return updateModel;


            }

            catch (Exception)
            {

                throw;
            }
        }

    }
}
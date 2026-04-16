using InfraProjectManagement.Areas.Admin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfraProjectManagement.Areas.Admin.Services
{
    public interface IUserService
    {
        IEnumerable<UserModel> GetAllUsers();
        UserModel GetUserById(int id);
        int CreateUser(UserModel model);
        int EditUser(UserModel model);
        bool DeleteUser(int id);
        UserModel AuthenticateUser(string email, string password);
        bool SaveDocument(DocumentModel model);

        bool RemoveAllDocument(int userid);

        bool RemoveDocument(int userid, int[] existingDocumentIds);

        int UpdatePassword(ChangePasswordModel loginModel);

        int UpdateProfile(ProfileUpdateModel userModel);

        ProfileUpdateModel GetProfileDetails(ProfileUpdateModel updateModel);
    }
}
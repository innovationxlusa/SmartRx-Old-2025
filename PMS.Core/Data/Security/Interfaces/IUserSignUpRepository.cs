using PMS.Core.Models.Prescription;
using PMS.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Security.Interfaces
{
  public  interface IUserSignUpRepository
    {
        UserSignUp Get(string mobileNo);
        int Create(UserSignUp user);
        UserSignUp ValidateOTP(UserSignUp user);
        int ActivateUser(UserSignUp user);
        int AddUserFolder(UserWiseFolder model, UserSignUp signupModel);
        int UserSignUpForGoogleLogIn(UserSignUp user);
        UserSignUp GetGoogleUser(string userId);
        int UpdateProfile(UserSignUp user);
    }
}

using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.BLL.Security.Interfaces
{
    public interface IUserSignUpManager
    {
        Message Create(UserSignUp model);
        Message ValidateOTP(UserSignUp model);
        Message UserSignUpForGoogleLogIn(GoogleUser model);
        Message UpdateProfile(UserSignUp model);
    }
}

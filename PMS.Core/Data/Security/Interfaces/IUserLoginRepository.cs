using PMS.Core.Models.Common;
using PMS.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Security.Interfaces
{
    public interface IUserLoginRepository
    {
        UserSignUp Get(string mobileNo);
        int UpdatePassword(string mobileNo, string password);
        int UserSignUpForGoogleLogIn(UserSignUp user);
        UserSignUp GetGoogleUser(string userId);
        UserSignUp GetProfileDetails(int userId);
        IEnumerable<CommonModel> GetActivityRewards(string userId);
    }
}

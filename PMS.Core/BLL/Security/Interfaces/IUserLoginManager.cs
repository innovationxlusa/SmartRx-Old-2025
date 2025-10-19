using PMS.Core.Models.Common;
using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.BLL.Security.Interfaces
{
    public interface IUserLoginManager
    {
        Message DoLogin(Login model);
        UserSignUp Get(Login model);
        void UpdatePassword(string mobileNo);
        Message DoLoginForGoogleUser(GoogleUser model);
        UserSignUp GetGoogleUser(string userId);
        UserSignUp GetProfileDetails(int userId);
        IEnumerable<CommonModel> GetActivityRewards(string userId);
    }
}

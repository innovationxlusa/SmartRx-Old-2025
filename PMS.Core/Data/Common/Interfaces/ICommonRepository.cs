using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Common.Interfaces
{
    public interface ICommonRepository
    {
        int CreateAwardLog(string userId, string prescriptionId, string activityId, string remarks);
    }
}

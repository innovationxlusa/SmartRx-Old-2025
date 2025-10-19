using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Utility.Data
{
   public class BllCommon
    {
        public DbContext _dbContext;
        public Message _vmReturn;

        public BllCommon()
        {
            _vmReturn = new Message();
            _dbContext = new DbContext(AppDbConnection.ConnectionString, "Microsoft.Data.SqlClient");
        }
    }
}

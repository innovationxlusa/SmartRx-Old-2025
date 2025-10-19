using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Utility.Data
{
   public class DatabaseConfiguration
    {
        public static string ConnectionString { get; set; }
        public static string DatabaseProvider { get; set; }
        public static string EntityProvider { get; set; }
        public static string ServerName { get; set; }
        public static string DatabaseName { get; set; }
        public static string UserId { get; set; }
        public static string Password { get; set; }
        public static int DefaultTimeout { get; set; }
    }
}

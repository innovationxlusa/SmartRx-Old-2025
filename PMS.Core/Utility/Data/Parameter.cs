using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Utility.Data
{
   public class Parameter
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public DbType Type { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Utility.Data
{
   public class DataCommon
    {
        public DbContext _dbContext;
        public List<Parameter> _inputParameters;
        public List<Parameter> _outputParameters;
        public string _query;
        public Boolean _isSuccess;
        public int _affectedRow;
        public DataCommon()
        {
            _inputParameters = new List<Parameter>();
            _outputParameters = new List<Parameter>();
        }
    }
}

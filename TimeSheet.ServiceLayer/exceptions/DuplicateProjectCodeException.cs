using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeSheet.ServiceLayer.exceptions
{
    public sealed class DuplicateProjectCodeException : AppException
    {
        public DuplicateProjectCodeException(string projectCode)
            : base($"Project code '{projectCode}' already exists") { }

    }
}


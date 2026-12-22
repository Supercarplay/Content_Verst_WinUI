using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class ServerException : Exception
    {
        public ServerException(string message):base(message) { }
    }
}

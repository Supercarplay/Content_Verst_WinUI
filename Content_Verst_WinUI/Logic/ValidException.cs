using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class ValidException:Exception
    {
        public ValidException(string message) : base(message) { }
    }
}

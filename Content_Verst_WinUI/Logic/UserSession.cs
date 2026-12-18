using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class UserSession
    {
        public UserSession(int id)
        {
            Id = id;
        }
        public int Id { get; set; }
    }
}

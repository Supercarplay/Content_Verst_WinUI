using Content_Verst_WinUI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class TableInfoPost
    {
        public int ID { get; set; }
        public DateTime dateTime { get; set;}
        public string NamePost { get; set; }

        public void loadPost(Database db) { 
        
        }
    }
}

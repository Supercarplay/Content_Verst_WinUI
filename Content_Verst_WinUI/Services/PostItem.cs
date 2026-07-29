using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Services
{
    internal class PostItem
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public DateTime Date_post { get; set; }
        public string name_post { get; set; }
        public string About_post { get; set; }
        public string Text_post { get; set; }
        public string Scenario_post { get; set; }
        public string ViewMedia_post { get; set; }
        public string Files { get; set; }
        public bool Approved { get; set; }
        public bool Published { get; set; }
    }
}

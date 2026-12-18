using Content_Verst_WinUI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content_Verst_WinUI.Logic
{
    internal class ContentElement
    {
        public int ID { get; set; }
        public DateTime dateTime { get; set;}
        public string NamePost { get; set; }
        public string AboutPost {  get; set; }
        public string TextPost { get; set; }
        public string ScriptPost { get; set; }
        public string FileURL {  get; set; }
        public bool IsPublished { get; set; }
        public bool IsApproved { get; set; }
        public string Tag { get; set; }

        public async void loadAllPost(Database db) { 
            
        }
    }
}
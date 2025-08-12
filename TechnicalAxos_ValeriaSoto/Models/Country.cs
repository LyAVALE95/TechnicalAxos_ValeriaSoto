using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TechnicalAxos_ValeriaSoto.Models
{
    public class Country
    {
        public Flags flags { get; set; } = new Flags();
        public required Name name { get; set; } 
        public List<string> capital { get; set; } = new List<string>();
    }
    public class Flags
    {
        public string png { get; set; } = string.Empty;
        public string svg { get; set; } = string.Empty;
        public string alt { get; set; } = string.Empty;
    }
    public class Name
    {
        public required string common { get; set; } 
        public string official { get; set; } = string.Empty;
        public NativeName nativeName { get; set; } = new NativeName();
    }

    public class NativeName
    {
        public Ron ron { get; set; } = new Ron();
    }

    public class Ron
    {
        public string official { get; set; } = string.Empty;
        public string common { get; set; } = string.Empty;
    }
}

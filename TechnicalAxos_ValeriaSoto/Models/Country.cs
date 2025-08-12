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
        public Flags flags { get; set; }
        public Name name { get; set; }
        public List<string> capital { get; set; }
    }
    public class Flags
    {
        public string png { get; set; }
        public string svg { get; set; }
        public string alt { get; set; }
    }
    public class Name
    {
        public string common { get; set; }
        public string official { get; set; }
        public NativeName nativeName { get; set; }
    }

    public class NativeName
    {
        public Ron ron { get; set; }
    }

    public class Ron
    {
        public string official { get; set; }
        public string common { get; set; }
    }
}

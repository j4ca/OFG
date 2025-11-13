using System.Collections.Generic;
using System.Xml.Linq;

namespace OFG.Models
{
    public class Function
    {
        public string Name { get; set; }
        public string Arg1 { get; set; }
        public string Arg2 { get; set; }
        public string Arg3 { get; set; }
        public List<ArgumentModifier> ArgMods { get; set; }

        public XElement ToXElement()
        {
            var element = new XElement("Function", new XAttribute("Name", Name), new XAttribute("Arg1", Arg1), new XAttribute("Arg2", Arg2), new XAttribute("Arg3", Arg3));

            foreach (var modifier in ArgMods ?? new List<ArgumentModifier>())
            {
                element.Add(modifier.ToXElement());
            }

            return element;
        }
    }
}

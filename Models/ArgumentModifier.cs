using System.Xml.Linq;

namespace OFG.Models
{
    public class ArgumentModifier
    {
        public int ForArg { get; set; }
        public string Name { get; set; }
        public string Arg1 { get; set; }
        public string Arg2 { get; set; }
        public string Arg3 { get; set; }

        public XElement ToXElement()
        {
            return new XElement("ArgMod", new XAttribute("ForArg", ForArg), new XAttribute("Name", Name), new XAttribute("Arg1", Arg1), new XAttribute("Arg2", Arg2), new XAttribute("Arg3", Arg3));
        }
    }
}

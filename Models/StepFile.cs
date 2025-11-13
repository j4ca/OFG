using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OFG.Models
{
    public class StepFile
    {
        public List<Step> Steps { get; set; }

        public XElement ToXElement()
        {
            var element = new XElement("Steps", new XAttribute("Set", 0));
            foreach (var item in Steps ?? new List<Step>())
            {
                element.Add(item.ToXElement());
            }

            return element;
        }
    }
}

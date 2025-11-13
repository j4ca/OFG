using System.Collections.Generic;
using System.Xml.Linq;

namespace OFG.Models
{
    public class Step
    {
        public string TagName { get; set; }
        public Dictionary<string, string> Attributes { get; set; }
        public List<Function> Functions { get; set; }
        public string Code { get; set; }

        public virtual XElement ToXElement()
        {
            var element = new XElement(TagName);

            foreach (var item in Attributes ?? new Dictionary<string, string>())
            {
                element.Add(new XAttribute(item.Key, item.Value));
            }

            foreach (var item in Functions ?? new List<Function>())
            {
                element.Add(item.ToXElement());
            }

            if (!string.IsNullOrWhiteSpace(Code))
            {
                element.Add(new XElement("Code", Code));
            }

            return element;
        }
    }

    public class For : Step
    {
        public List<Step> Steps { get; set; }

        public override XElement ToXElement()
        {
            var element = base.ToXElement();

            foreach (var item in Steps ?? new List<Step>())
            {
                element.Add(item.ToXElement());
            }

            return element;
        }
    }

    public class Foreach : Step
    {
        public List<Step> Steps { get; set; }

        public override XElement ToXElement()
        {
            var element = base.ToXElement();

            foreach (var item in Steps ?? new List<Step>())
            {
                element.Add(item.ToXElement());
            }

            return element;
        }
    }

    public class If : Step
    {
        public Conditions Conditions { get; set; }
        public List<Step> ThenSteps { get; set; }
        public List<Step> ElseStep { get; set; }

        public override XElement ToXElement()
        {
            var element = base.ToXElement();
            element.Add(Conditions?.ToXElement());
            element.Add("Then");
            element.Add("Else");
            foreach (var item in ThenSteps ?? new List<Step>())
            {
                element.Element("Then").Add(item.ToXElement());
            }

            foreach (var item in ElseStep ?? new List<Step>())
            {
                element.Element("Else").Add(item.ToXElement());
            }

            return element;
        }
    }

    public class Conditions
    {
        public string Operator { get; set; }
        public List<Condition> ConditionList { get; set; }

        public XElement ToXElement()
        {
            var element = new XElement("Conditions", new XAttribute("Operator", Operator));

            foreach (var item in ConditionList ?? new List<Condition>())
            {
                element.Add(item.ToXElement());
            }

            return element;
        }
    }

    public class Condition
    {
        public string Operator { get; set; }
        public string Operand { get; set; }
        public List<Step> EvaluationSteps { get; set; }
        public List<Function> EvaluationFunctions { get; set; }

        public XElement ToXElement()
        {
            var element = new XElement("Condition", new XAttribute("Operator", Operator), new XAttribute("Operand", Operand));

            foreach (var item in EvaluationSteps ?? new List<Step>())
            {
                element.Add(item.ToXElement());
            }

            foreach (var item in EvaluationFunctions ?? new List<Function>())
            {
                element.Add(item.ToXElement());
            }

            return element;
        }
    }
}

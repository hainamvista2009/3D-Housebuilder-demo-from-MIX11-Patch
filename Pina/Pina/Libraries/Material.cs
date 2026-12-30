using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Xml.Linq;
using Pina;
using Pina.Instances;

namespace Pina.Libraries
{
    public class Material
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        public EffectInstance Effect { get; private set; }

        public Material(XElement root)
        {
            if (root.Name != Xml.NS + "material")
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value; // May be null

            if (Id == null)
            {
                throw new MissingAttribute("Id", "<material>");
            }

            //<instance_effect url="#Blue-fx"/>

            var instanceEffectXml = root.Element(Xml.NS + "instance_effect");

            if (instanceEffectXml == null)
            {
                throw new MissingChildElement("<instance_effect>", "<material>");
            }

            Effect = new EffectInstance(instanceEffectXml);
        }
    }
}

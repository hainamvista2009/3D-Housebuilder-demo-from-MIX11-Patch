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

namespace Pina.Libraries.GeometryTypes
{
    public enum GeometryBaseType
    {
        Mesh,
        Unknown
    }

    public class GeometryBase
    {
        virtual public XName ExpectedChildElementName
        {
            get
            {
                // Note to override you should include the namespace
                return Xml.NS + "unknown";
            }
        }

        public string Name { get; private set; }
        public string Id { get; private set; }
        public GeometryBaseType Type { get; private set; }

        public GeometryBase(XElement root)
        {
            // Check the root element name

            if (ExpectedChildElementName != Xml.NS + "unknown")
            {
                if (root.Element(ExpectedChildElementName) == null)
                {
                    throw new MissingChildElement(ExpectedChildElementName.ToString(), "<geometry>");
                }
            }

            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value;
            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            GeometryBaseType type;

            if (Enum.TryParse<GeometryBaseType>(root.Name.ToString(), out type))
            {
                Type = type;
            }
            else
            {
                Type = GeometryBaseType.Unknown;
            }
        }

    }
}

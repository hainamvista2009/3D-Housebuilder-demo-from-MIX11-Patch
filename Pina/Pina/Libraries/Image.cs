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

namespace Pina.Libraries
{
    public class Image
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string InitFrom { get; private set; }

        public Image(XElement root)
        {
            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value;
            InitFrom = root.Element(Xml.NS + "init_from") == null ? null : root.Element(Xml.NS + "init_from").Value;

            if (Id == null)
            {
                throw new MissingAttribute("id", root.Name.ToString());
            }
            else if (Name == null)
            {
                throw new MissingAttribute("name", root.Name.ToString());
            }
            else if (InitFrom == null)
            {
                throw new MissingChildElement("init_from", root.Name.ToString());
            }
        }
    }
}

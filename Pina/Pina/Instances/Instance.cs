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

namespace Pina.Instances
{
    public class Instance
    {
        public virtual string ElementName
        {
            get
            {
                return "unknown";
            }
        }

        public string Url { get; private set; }

        public Instance(XElement root, bool hasUrl)
        {
            if (root.Name != Xml.NS + ElementName)
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            if (hasUrl)
            {
                Url = root.Attribute("url") == null ? null : root.Attribute("url").Value;

                if (Url == null)
                {
                    throw new MissingAttribute("url", ElementName);
                }

                Url = Url.TrimStart('#');
            }
        }

        public Instance(XElement root)
            : this(root, true)
        {

        }
    }
}

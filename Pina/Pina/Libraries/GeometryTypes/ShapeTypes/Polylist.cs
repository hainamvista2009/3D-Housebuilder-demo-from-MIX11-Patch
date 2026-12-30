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
using System.Collections.ObjectModel;
using System.Xml.Linq;

namespace Pina.Libraries.GeometryTypes.ShapeTypes
{
    public class Polylist : ShapeBase
    {
        public Collection<int> VCount { get; private set; }

        override public string ElementName
        {
            get
            {
                // Note to override you should include the namespace
                return "polylist";
            }
        }

        public Polylist(XElement root)
            : base(root)
        {
            //<polylist count="6" material="BlueSG">

            Material = root.Attribute("material") == null ? null : root.Attribute("material").Value;

            string parseMe = root.Element(Xml.NS + "vcount") == null ? null : root.Element(Xml.NS + "vcount").Value;

            if (parseMe == null)
            {
                throw new MissingAttribute("vcount", "<polylist>");
            }

            foreach (string parsedStr in parseMe.Split(' '))
            {
                if (VCount == null)
                {
                    VCount = new Collection<int>();
                }

                VCount.Add(int.Parse(parsedStr));
            }
        }
    }
}

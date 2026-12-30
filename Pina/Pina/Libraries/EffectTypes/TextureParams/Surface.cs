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

namespace Pina.Libraries.EffectTypes.TextureParams
{
    public class Surface : NewParam
    {
        public override string NewParamType
        {
            get
            {
                return "surface";
            }
        }

        public string SurfaceType { get; private set; }
        public string InitFrom { get; private set; }

        public Surface(XElement root)
            : base(root)
        {
            XElement child = root.Element(Xml.NS + "surface");

            if (child == null)
            {
                throw new MissingChildElement("surface", "newparam");
            }

            SurfaceType = child.Attribute("type") == null ? null : child.Attribute("type").Value;

            if (SurfaceType == null)
            {
                throw new MissingAttribute("type", "surface");
            }

            InitFrom = child.Element(Xml.NS + "init_from") == null ? null : child.Element(Xml.NS + "init_from").Value;

            if (InitFrom == null)
            {
                throw new MissingChildElement("init_from", "surface");
            }
        }
    }
}

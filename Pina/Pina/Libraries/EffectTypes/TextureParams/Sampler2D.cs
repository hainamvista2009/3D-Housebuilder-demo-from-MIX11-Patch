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
    public class Sampler2D : NewParam
    {
        public override string NewParamType
        {
            get
            {
                return "sampler2D";
            }
        }

        public string Source { get; private set; }

        public Sampler2D(XElement root)
            : base(root)
        {
            XElement child = root.Element(Xml.NS + "sampler2D");

            if (child == null)
            {
                throw new MissingChildElement("sampler2d", "newparam");
            }

            Source = child.Element(Xml.NS + "source") == null ? null : child.Element(Xml.NS + "source").Value;

            if (Source == null)
            {
                throw new MissingChildElement("source", "sampler2d");
            }
        }
    }
}

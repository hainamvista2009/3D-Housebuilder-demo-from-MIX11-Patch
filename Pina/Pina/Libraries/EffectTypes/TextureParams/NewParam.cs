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
    public class NewParam
    {
        virtual public string NewParamType
        {
            get
            {
                return "unknown";
            }
        }

        public string Sid { get; private set; }

        public NewParam(XElement root)
        {
            if (root.Name != Xml.NS + "newparam")
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Sid = root.Attribute("sid") == null ? null : root.Attribute("sid").Value;

            if (Sid == null)
            {
                throw new MissingAttribute("sid", "newparam");
            }
        }

    }
}

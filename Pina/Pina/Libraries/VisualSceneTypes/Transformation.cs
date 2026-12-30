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

namespace Pina.Libraries.VisualSceneTypes
{
    public class Transformation
    {
        public string Sid { get; private set; }

        virtual public string ElementName
        {
            get
            {
                return "unknown";
            }
        }

        internal void ParseValues(string strValue, out double x, out double y, out double z)
        {
            double tmpX;
            double tmpY;
            double tmpZ;

            if (strValue != null)
            {
                string[] strParts = strValue.Split(' ');

                if (strParts.Length < 3)
                {
                    throw new InvalidElementValue(ElementName);
                }

                if ((!double.TryParse(strParts[0], out tmpX)) || (!double.TryParse(strParts[1], out tmpY)) || (!double.TryParse(strParts[2], out tmpZ)))
                {
                    throw new InvalidElementValue(ElementName);
                }

                x = tmpX;
                y = tmpY;
                z = tmpZ;
            }
            else
            {
                throw new InvalidElementValue(ElementName);
            }
        }

        internal void ParseValues(string strValue, out double d1, out double d2, out double d3, out double d4)
        {
            double tmpD1;
            double tmpD2;
            double tmpD3;
            double tmpD4;

            if (strValue != null)
            {
                string[] strParts = strValue.Split(' ');

                if (strParts.Length < 4)
                {
                    throw new InvalidElementValue(ElementName);
                }

                if ((!double.TryParse(strParts[0], out tmpD1)) || (!double.TryParse(strParts[1], out tmpD2)) || (!double.TryParse(strParts[2], out tmpD3)) || (!double.TryParse(strParts[3], out tmpD4)))
                {
                    throw new InvalidElementValue(ElementName);
                }

                d1 = tmpD1;
                d2 = tmpD2;
                d3 = tmpD3;
                d4 = tmpD4;
            }
            else
            {
                throw new InvalidElementValue(ElementName);
            }
        }

        public Transformation(XElement root)
            : this(GetSid(root))
        {
            if (root.Name != Xml.NS + ElementName)
            {
                throw new InvalidElementName(root.Name.ToString());
            }
        }

        public Transformation(string sid)
        {
            Sid = sid;
        }

        internal static string GetSid(XElement root)
        {
            string sid = root.Attribute("sid") == null ? null : root.Attribute("sid").Value;

            if (sid == null)
            {
                throw new MissingAttribute("sid", root.Name.ToString());
            }

            return sid;
        }
    }
}

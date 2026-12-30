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
    public class Rotate : Transformation
    {
        public double[] Values { get; private set; }

        public override string ElementName
        {
            get
            {
                return "rotate";
            }
        }

        public Rotate(XElement root) : base(root)
        {
            double tmpDouble1;
            double tmpDouble2;
            double tmpDouble3;
            double tmpDouble4;

            string tmpStr;
            string[] tmpStrParsed;

            tmpStr = root.Value;

            if (tmpStr == null)
            {
                throw new InvalidElementValue(ElementName);
            }

            tmpStrParsed = tmpStr.Split(' ');

            if (tmpStrParsed.Length != 4)
            {
                throw new InvalidElementValue(ElementName);
            }

            ParseValues(tmpStr, out tmpDouble1, out tmpDouble2, out tmpDouble3, out tmpDouble4);
            Values = new double[] { tmpDouble1, tmpDouble2, tmpDouble3, tmpDouble4 };
        }

        public Rotate(double x, double y, double z, double r)
            : base("unknown")
        {
            Values = new double[] { x, y, z, r };
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            Rotate p = obj as Rotate;
            if ((System.Object)p == null)
            {
                return false;
            }

            if (Values.Length != p.Values.Length)
            {
                return false;
            }

            for (int i = 0; i < Values.Length; i++)
            {
                if (Values[i] != p.Values[i])
                {
                    return false;
                }
            }

            return true;
        }

        public bool Equals(Translate p)
        {
            if (p == null)
            {
                return false;
            }

            return Equals((System.Object)p);
        }

        public override int GetHashCode()
        {
            return Values.GetHashCode();
        }
    }
}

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

namespace Pina.Libraries.VisualSceneTypes
{
    public class Translate : Transformation
    {
        public double[] Offset { get; private set; }
        public override string ElementName
        {
            get
            {
                return "translate";
            }
        }

        public Translate(XElement root) 
            : base(root)
        {
            string tmpStr;
            string[] tmpStrParsed;
            double tmpDouble1;
            double tmpDouble2;
            double tmpDouble3;

            tmpStr = root.Value;

            if (tmpStr == null)
            {
                throw new InvalidElementValue(ElementName);
            }

            tmpStrParsed = tmpStr.Split(' ');

            if (tmpStrParsed.Length != 3)
            {
                throw new InvalidElementValue(ElementName);
            }

            ParseValues(tmpStr, out tmpDouble1, out tmpDouble2, out tmpDouble3);

            Offset = new double[] { tmpDouble1, tmpDouble2, tmpDouble3 };
        }

        public Translate(double x, double y, double z)
            : base("unknown")
        {
            Offset = new double[] { x, y, z };
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            Translate p = obj as Translate;
            if ((System.Object)p == null)
            {
                return false;
            }

            if (Offset.Length != p.Offset.Length)
            {
                return false;
            }

            for (int i = 0; i < Offset.Length; i++ )
            {
                if (Offset[i] != p.Offset[i])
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
            return Offset.GetHashCode();
        }
    }
}

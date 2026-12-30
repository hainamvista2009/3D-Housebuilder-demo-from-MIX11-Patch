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
using System.Text;

namespace Pina.Core.Values
{
    public class ColorValue
        : ValueBase
    {
        public float R { get; private set; }
        public float G { get; private set; }
        public float B { get; private set; }
        public float A { get; private set; }

        public ColorValue(float r, float g, float b, float a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public ColorValue(float[] values)
            : this(values[0], values[1], values[2], values[3])
        {

        }

        public ColorValue(string parentElement, string elementValue)
            : this(ParseColorElement(parentElement, elementValue))
        {

        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            ColorValue p = obj as ColorValue;
            if ((System.Object)p == null)
            {
                return false;
            }
            return (R == p.R) && (G == p.G) && (B == p.B) && (A == p.A);
        }

        public bool Equals(ColorValue p)
        {
            if (p == null)
            {
                return false;
            }

            return Equals((System.Object)p);
        }

        public override int GetHashCode()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(R);
            sb.Append("r");
            sb.Append(G);
            sb.Append("g");
            sb.Append(B);
            sb.Append("b");
            sb.Append(A);
            sb.Append("a");

            return sb.ToString().GetHashCode();
        }

        internal static float[] ParseColorElement(string parentElement, string elementValue)
        {
            string[] tmpStrArray;
            float tmpDouble1;
            float tmpDouble2;
            float tmpDouble3;
            float tmpDouble4;

            tmpStrArray = elementValue.Split(' ');

            if ((tmpStrArray == null) || (tmpStrArray.Length != 4))
            {
                throw new InvalidElementValue(parentElement);
            }

            if ((!float.TryParse(tmpStrArray[0], out tmpDouble1)) || (!float.TryParse(tmpStrArray[1], out tmpDouble2)) || (!float.TryParse(tmpStrArray[2], out tmpDouble3)) || (!float.TryParse(tmpStrArray[3], out tmpDouble4)))
            {
                throw new InvalidElementValue(parentElement);
            }

            return new float[] { tmpDouble1, tmpDouble2, tmpDouble3, tmpDouble4 };
        }
    }
}

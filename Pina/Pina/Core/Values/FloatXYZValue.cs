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
    public class FloatXYZValue
        : ValueBase
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public FloatXYZValue(float x, float y, float z)
        {
            X = x; Y = y; Z = z;
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            FloatXYZValue p = obj as FloatXYZValue;
            if ((System.Object)p == null)
            {
                return false;
            }
            return (X == p.X) && (Y == p.Y) && (Z == p.Z);
        }

        public bool Equals(FloatXYZValue p)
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

            sb.Append(X);
            sb.Append("x");
            sb.Append(Y);
            sb.Append("y");
            sb.Append(Z);
            sb.Append("z");

            return sb.ToString().GetHashCode();
        }
    }
}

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
    public class FloatUVValue
        : ValueBase
    {
        public float U { get; private set; }
        public float V { get; private set; }

        public FloatUVValue(float s, float t)
        {
            U = s;
            V = t;
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            FloatUVValue p = obj as FloatUVValue;
            if ((System.Object)p == null)
            {
                return false;
            }
            return (U == p.U) && (V == p.V);
        }

        public bool Equals(FloatUVValue p)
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

            sb.Append(U);
            sb.Append("u");
            sb.Append(V);
            sb.Append("v");

            return sb.ToString().GetHashCode();
        }
    }
}

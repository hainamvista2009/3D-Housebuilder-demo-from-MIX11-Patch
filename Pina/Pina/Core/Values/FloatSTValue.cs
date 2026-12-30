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
    public class FloatSTValue
        : ValueBase
    {
        public float S { get; private set; }
        public float T { get; private set; }

        public FloatSTValue(float s, float t)
        {
            S = s;
            T = t;
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            FloatSTValue p = obj as FloatSTValue;
            if ((System.Object)p == null)
            {
                return false;
            }
            return (S == p.S) && (T == p.T);
        }

        public bool Equals(FloatSTValue p)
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

            sb.Append(S);
            sb.Append("s");
            sb.Append(T);
            sb.Append("t");

            return sb.ToString().GetHashCode();
        }
    }
}

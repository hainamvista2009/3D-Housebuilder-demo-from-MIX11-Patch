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
using System.Collections.ObjectModel;
using System.Xml.Linq;
using Pina.Core.Values;

namespace Pina.Core.ValueCollections
{
    public class FloatSTValueCollection 
        : FloatValueCollection
    {
        public Collection<FloatSTValue> STValues { get; private set; }

        public FloatSTValueCollection(XElement root, Accessor accessor)
            : base(root, accessor)
        {

            if (accessor.Type == Accessor.AccessorType.ST)
            {
                STValues = ParseSTCollection(root);
            }
            else
            {
                throw new AccessorNotSupported();
            }
        }

        internal Collection<FloatSTValue> ParseSTCollection(XElement root)
        {
            Collection<FloatSTValue> coordinates = new Collection<FloatSTValue>();
            string line = root.Value;

            if (root.Name != Xml.NS + "float_array")
            {
                throw new InvalidElementName("<float_array>");
            }
            else if (line == null)
            {
                throw new InvalidElementValue("<float_array>");
            }

            string[] parts = line.Split(new Char[] { ',', ' ' });

            if (parts.Length < 2)
            {
                return null;
            }

            for (int i = 0; i < parts.Length; )
            {
                string s = null, t = null;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    s = parts[i];
                }

                i++;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    t = parts[i];
                }

                i++;
                if ((s == null) || (t == null))
                {
                    return null;
                }

                coordinates.Add(new FloatSTValue(float.Parse(s), float.Parse(t)));
            }

            return coordinates;
        }
    }
}

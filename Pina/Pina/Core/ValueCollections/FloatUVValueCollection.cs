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
    public class FloatUVValueCollection 
        : FloatValueCollection
    {
        public Collection<FloatUVValue> Values { get; private set; }

        public FloatUVValueCollection(XElement root, Accessor accessor)
            : base(root, accessor)
        {

            if (accessor.Type == Accessor.AccessorType.UV)
            {
                Values = ParseSTCollection(root);
            }
            else
            {
                throw new AccessorNotSupported();
            }
        }

        internal Collection<FloatUVValue> ParseSTCollection(XElement root)
        {
            Collection<FloatUVValue> coordinates = new Collection<FloatUVValue>();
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
                string u = null, v = null;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    u = parts[i];
                }

                i++;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    v = parts[i];
                }

                i++;
                if ((u == null) || (v == null))
                {
                    return null;
                }

                coordinates.Add(new FloatUVValue(float.Parse(u), float.Parse(v)));
            }

            return coordinates;
        }
    }
}

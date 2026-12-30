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
using System.Collections.ObjectModel;
using Pina.Core.Values;

namespace Pina.Core.ValueCollections
{
    public class FloatXYZValueCollection
        : FloatValueCollection
    {
        public Collection<FloatXYZValue> XYZValues { get; private set; }

        public FloatXYZValueCollection(XElement root, Accessor accessor)
            : base(root, accessor)
        {

            if (accessor.Type == Accessor.AccessorType.XYZ)
            {
                XYZValues = ParseXYZCollection(root);
            }
            else
            {
                throw new AccessorNotSupported();
            }
        }

        internal Collection<FloatXYZValue> ParseXYZCollection(XElement root)
        {
            Collection<FloatXYZValue> coordinates = new Collection<FloatXYZValue>();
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

            if (parts.Length < 3)
            {
                return null;
            }

            for (int i = 0; i < parts.Length; )
            {
                string x = null, y = null, z = null;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    x = parts[i];
                }

                i++;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    y = parts[i];
                }

                i++;
                if (!String.IsNullOrEmpty(parts[i]) && !String.IsNullOrWhiteSpace(parts[i]))
                {
                    z = parts[i];
                }

                i++;

                if ((x == null) || (y == null) || (z == null))
                {
                    return null;
                }

                coordinates.Add(new FloatXYZValue(float.Parse(x), float.Parse(y), float.Parse(z)));

            }

            return coordinates;
        }

    }
}

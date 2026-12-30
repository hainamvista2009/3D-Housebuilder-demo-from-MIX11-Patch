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

namespace Pina.Core.ValueCollections
{
    public class FloatValueCollection
    {
        public string Id { get; private set; }

        /// <summary>
        /// The number of floats in the collection irrespecive of the accessor directives
        /// </summary>
        public int RawCount { get; private set; }

        public FloatValueCollection(XElement root, Accessor accessor)
        {
            if (root.Attribute("count") != null)
            {
                RawCount = int.Parse(root.Attribute("count").Value);
            }
            else
            {
                throw new MissingAttribute("count", "<float_array>");
            }

            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
        }
    }
}

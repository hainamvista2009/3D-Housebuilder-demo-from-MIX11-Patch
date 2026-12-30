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
using System.IO;
using System.Collections.ObjectModel;
using System.Xml.Linq;
using System.Text;
using Pina.Core.Values;
using Pina;
using System.Collections.Generic;
using Pina.Core.ValueCollections;

namespace Pina.Core
{
    // Base class for sources
    // TODO: Implement these
    //IDREF_array [0..1] +
    //Name_array [0..1] +
    //bool_array [0..1] +
    //int_array [0..1] +

    public class Source
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Asset Asset { get; set; }
        public Accessor Accessor { get; private set; }

        public FloatValueCollection Values { get; private set; }

        public Source(XElement root)
        {
            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value;
            Asset = root.Element(Xml.NS + "asset") == null ? null : new Asset(root.Element(Xml.NS + "asset"));

            if (root.Element(Xml.NS + "technique_common") != null)
            {
                var accessor = root.Element(Xml.NS + "technique_common").Element(Xml.NS + "accessor");

                if (accessor == null)
                {
                    throw new MissingChildElement("<accessor>", "<source>/<technique_common>");
                }
                else
                {
                    Accessor = new Accessor(accessor);
                }
            }
            else
            {
                throw new MissingChildElement("<technique_common>", "<source>");
            }

            var floatArrayXml = root.Element(Xml.NS + "float_array");

            switch (Accessor.Type)
            {
                case Accessor.AccessorType.XYZ:
                    Values = new FloatXYZValueCollection(floatArrayXml, Accessor);
                    break;
                case Accessor.AccessorType.ST:
                    Values = new FloatSTValueCollection(floatArrayXml, Accessor);
                    break;
                case Accessor.AccessorType.UV:
                    Values = new FloatUVValueCollection(floatArrayXml, Accessor);
                    break;
                default:
                    throw new AccessorNotSupported();
            }

        }
    }
}

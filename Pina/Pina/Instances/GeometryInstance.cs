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

namespace Pina.Instances
{
    public class GeometryInstance
        : Instance
    {
        public override string ElementName
        {
            get
            {
                return "instance_geometry";
            }
        }

        public Collection<MaterialInstance> MaterialInstances { get; private set; }


        public GeometryInstance(XElement root)
            : base(root)
        {
            if (root.Element(Xml.NS + "bind_material") != null)
            {
                var technique = root.Element(Xml.NS + "bind_material").Element(Xml.NS + "technique_common");

                if (technique != null)
                {
                    foreach (XElement instanceMaterialXml in technique.Elements(Xml.NS + "instance_material"))
                    {
                        if (MaterialInstances == null)
                        {
                            MaterialInstances = new Collection<MaterialInstance>();
                        }

                        MaterialInstance materialInstance = new MaterialInstance(instanceMaterialXml);

                        MaterialInstances.Add(materialInstance);
                    }
                }
            }
        }
    }
}

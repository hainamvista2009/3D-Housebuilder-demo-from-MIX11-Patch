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
using Pina.Instances;
using System.Collections.ObjectModel;

namespace Pina
{
    public class Scene
    {
        public Collection<Instance> Instances;

        public Scene(XElement root)
        {
            if (root.Name != Xml.NS + "scene")
            {
                throw new InvalidElementName("scene");
            }

            foreach (XElement childElement in root.Elements())
            {
                if (childElement.Name == Xml.NS + "instance_visual_scene")
                {
                    if (Instances == null)
                    {
                        Instances = new Collection<Instance>();
                    }

                    Instances.Add(new VisualSceneInstance(childElement));
                }
            }
        }
    }
}

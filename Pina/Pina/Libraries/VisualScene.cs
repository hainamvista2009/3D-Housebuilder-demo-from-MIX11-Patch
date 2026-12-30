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
using Pina.Libraries.VisualSceneTypes;
using Pina.Instances;

namespace Pina.Libraries
{

    public class Node
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        public Collection<Node> Children { get; private set; }

        // instances
        public Collection<Instance> Instances { get; private set; }

        // <skew> not yet supported
        public Collection<Transformation> Transformations {get; private set; }
        public Node (XElement rootXml)
	    {
            if (rootXml.Name != Xml.NS + "node")
            {
                throw new InvalidElementName(rootXml.Name.ToString());
            }

            Id = rootXml.Attribute("id") == null ? null : rootXml.Attribute("id").Value;

            if (Id == null)
            {
                throw new MissingAttribute("id", "<node>");
            }

            // parse optional name element

            Name = rootXml.Attribute("name") == null ? null : rootXml.Attribute("name").Value;

            foreach (XElement childElement in rootXml.Elements())
            {
                Transformation transform = null; // only one can be non-null
                Instance instance = null;

                if (childElement.Name == Xml.NS + "node")
                {
                    if (Children == null)
                    {
                        Children = new Collection<Node>();
                    }

                    Children.Add(new Node(childElement));
                }
                else if (childElement.Name == Xml.NS + "translate")
                {
                    transform = new Translate(childElement);
                }
                else if (childElement.Name == Xml.NS + "rotate")
                {
                    transform = new Rotate(childElement);
                }
                else if (childElement.Name == Xml.NS + "scale")
                {
                    transform = new Scale(childElement);
                }
                else if (childElement.Name == Xml.NS + "matrix")
                {
                    transform = new VisualSceneTypes.Matrix(childElement);
                }
                else if (childElement.Name == Xml.NS + "lookat")
                {
                    transform = new LookAt(childElement);
                }
                    // parse the instances
                else if (childElement.Name == Xml.NS + "instance_camera")
                {
                    instance = new CameraInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_effect")
                {
                    instance = new EffectInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_geometry")
                {
                    instance = new GeometryInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_light")
                {
                    instance = new LightInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_material")
                {
                    instance = new MaterialInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_node")
                {
                    instance = new NodeInstance(childElement);
                }
                else if (childElement.Name == Xml.NS + "instance_visual_scene")
                {
                    instance = new VisualSceneInstance(childElement);
                }

                if (transform != null)
                {
                    if (Transformations == null)
                    {
                        Transformations = new Collection<Transformation>();
                    }

                    Transformations.Add(transform);
                }
                else if (instance != null)
                {
                    if (Instances == null)
                    {
                        Instances = new Collection<Instance>();
                    }

                    Instances.Add(instance);
                }
            }
	    }
    }

    public class VisualScene
    {
        public string Id { get; private set; }
        public string Name  { get; private set; }
        public Collection<Node> Nodes { get; private set; }

        public VisualScene(XElement root)
        {
            //visual_scene id="VisualSceneNode" name="untitled">

            if (root.Name != Xml.NS + "visual_scene")
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value; // Name is optional

            if (Id == null)
            {
                throw new MissingAttribute("id", "<visual_scene>");
            }

            foreach( XElement nodeXml in root.Elements(Xml.NS + "node"))
            {
                if (Nodes == null)
                {
                    Nodes = new Collection<Node>();
                }

                Nodes.Add(new Node(nodeXml));
            }
        }
    }
}

using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Xml.Linq;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using Pina.Core;
using Pina.Libraries.GeometryTypes.ShapeTypes;

namespace Pina.Libraries.GeometryTypes
{
    // TODO: Possibly extract this into core
    public class Vertices
    {
        public string Id { get; private set; }
        public Input Input { get; private set; }

        public Vertices(XElement root)
        {
            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;

            if (Id == null)
            {
                throw new MissingAttribute("id", "<vertices>");
            }

            Input = root.Element(Xml.NS + "input") == null ? null : new Input(root.Element(Xml.NS + "input"));
        }
    }

    public class Mesh : GeometryBase
    {
        override public XName ExpectedChildElementName
        {
            get
            {
                return Xml.NS + "mesh";
            }
        }

        public Dictionary<string, Core.Source> Sources { get; private set; }

        public Vertices Vertices { get; private set; }

        public Collection<ShapeBase> Shapes { get; private set; }

        public Mesh(XElement root) : base(root)
        {
            XElement meshXml = root.Element(Xml.NS + "mesh");

            foreach (XElement sourceXml in meshXml.Elements(Xml.NS + "source"))
            {
                Core.Source source = new Core.Source(sourceXml);

                if (Sources == null)
                {
                    Sources = new Dictionary<string, Core.Source>();
                }

                Sources.Add(source.Id, source);
            }

            if (meshXml.Element(Xml.NS + "vertices") != null)
            {
                Vertices = new Vertices(meshXml.Element(Xml.NS + "vertices"));
            }
            else
            {
                throw new MissingChildElement("<vertices>", "<mesh>");
            }

            // Parse shapes: polylist and triangles etc
            foreach (XElement polylistXml in meshXml.Elements(Xml.NS + "polylist"))
            {
                ShapeTypes.Polylist polylist = new ShapeTypes.Polylist(polylistXml);

                if (Shapes == null)
                {
                    Shapes = new Collection<ShapeBase>();
                }
                Shapes.Add(polylist);
            }

            foreach (XElement trianglesXml in meshXml.Elements(Xml.NS + "triangles"))
            {
                ShapeTypes.Triangles triangles = new ShapeTypes.Triangles(trianglesXml);
                if (Shapes == null)
                {
                    Shapes = new Collection<ShapeBase>();
                }

                Shapes.Add(triangles);
            }
        }
    }
}

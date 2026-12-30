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
using System.Collections.Generic;
using Pina.Core;
using System.Collections.ObjectModel;
using Pina.Core.Values;
using Pina.Core.ValueCollections;

namespace Pina.Libraries.GeometryTypes.ShapeTypes
{
    public class ShapeBase
    {
        public int Count { get; private set; }
        public string Material { get; set; }

        /// <summary>
        /// Maps an input semantic type to an input object
        /// </summary>
        public Dictionary<SemanticType.SemanticTypes, Input> Inputs { get; private set; }

        public Collection<int> P { get; private set; }

        virtual public string ElementName
        {
            get
            {
                // Note to override you should include the namespace
                return "unknown";
            }
        }

        public ShapeBase(XElement root)
        {
            if (root.Name != Xml.NS + ElementName)
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Count = root.Attribute("count") == null ? 0 : int.Parse(root.Attribute("count").Value);

            if (Count == 0)
            {
                throw new MissingAttribute("count", ElementName);
            }

            Material = root.Attribute("material") == null ? null : root.Attribute("material").Value;

            if (Material == null)
            {
                throw new MissingAttribute("material", ElementName);
            }

            foreach (XElement inputXml in root.Elements(Xml.NS + "input"))
            {
                if (Inputs == null)
                {
                    Inputs = new Dictionary<SemanticType.SemanticTypes, Input>();
                }

                Input input = new Input(inputXml);

                Inputs.Add(input.Semantic, input);
            }

            // Note: not all shapes might have the <P> element

            if (root.Element(Xml.NS + "p") == null)
            {
                throw new MissingChildElement("<p>", ElementName);
            }

            string parseMe = root.Element(Xml.NS + "p") == null ? null : root.Element(Xml.NS + "p").Value;

            foreach (string parsedStr in parseMe.Split(' '))
            {
                if (P == null)
                {
                    P = new Collection<int>();
                }

                P.Add(int.Parse(parsedStr));
            }
        }


        public class PTraverse
        {
            internal Dictionary<string, Source> SourceNameToSource { get; private set; }
            internal int index;
            internal ShapeBase m_Shape;

            internal PTraverse(ShapeBase shape, GeometryBase geometry)
            {
                index = 0;
                m_Shape = shape;

                SourceNameToSource = new Dictionary<string,Source>();

                if (geometry is Mesh)
                {
                    // Determine where the eventual source is because the input source references
                    // another element that in turn has an input.
                    Mesh mesh = (Mesh) geometry;
                    foreach (KeyValuePair<SemanticType.SemanticTypes, Input> pair in shape.Inputs)
                    {
                        string newSourceName;
                        if (pair.Key == SemanticType.SemanticTypes.Vertex)
                        {
                            // Vertex inputs can point to vertex element which then contains
                            // to an input
                            if (mesh.Vertices.Id == pair.Value.SourceName)
                            {
                                newSourceName = mesh.Vertices.Input.SourceName;
                            }
                            else
                            {
                                newSourceName = pair.Value.SourceName;
                            }
                        }
                        else
                        {
                            newSourceName = pair.Value.SourceName;
                        }

                        SourceNameToSource.Add(pair.Value.SourceName, mesh.Sources[newSourceName]);
                    }
                }
                else
                {
                    throw new GeometryTypeNotSupported();
                }
            }

            /// <summary>
            /// Collects all the values from P in the stride and maps them to the appropriate input value, such
            /// as vertex, normals, etc.
            /// </summary>
            /// <param name="marker">Marker indicating current location in p</param>
            /// <returns>
            /// A dictionary mapping the semantic type to a value which will either be of type FloatSTValue, 
            /// FloatUVValue, or FloatXYZValue, depending on the semantic type.
            /// </returns>
            public Dictionary<SemanticType.SemanticTypes, ValueBase> Next()
            {
                int stride = m_Shape.Inputs.Count;

                if (stride == 0)
                {
                    return null;
                }
                else if (index >= m_Shape.P.Count)
                {
                    return null;
                }

                Dictionary<SemanticType.SemanticTypes, ValueBase> valueReturn = new Dictionary<SemanticType.SemanticTypes, ValueBase>();

                foreach (KeyValuePair<SemanticType.SemanticTypes, Input> pair in m_Shape.Inputs)
                {
                    ValueBase value;
                    Source source = SourceNameToSource[pair.Value.SourceName];

                    FloatValueCollection values = source.Values;

                    if (values is FloatSTValueCollection)
                    {
                        FloatSTValueCollection tValues = (FloatSTValueCollection)values;

                        value = tValues.STValues[m_Shape.P[index]];
                    }
                    else if (values is FloatUVValueCollection)
                    {
                        FloatUVValueCollection tValues = (FloatUVValueCollection)values;

                        value = tValues.Values[m_Shape.P[index]];
                    }
                    else if (values is FloatXYZValueCollection)
                    {
                        FloatXYZValueCollection tValues = (FloatXYZValueCollection)values;

                        value = tValues.XYZValues[m_Shape.P[index]];
                    }
                    else
                    {
                        throw new ValueTypeNotSupported();
                    }

                    valueReturn.Add(pair.Value.Semantic, value);

                    index++;
                }

                return valueReturn;
            }
        }

        /// <summary>
        /// Begin traversal of P
        /// </summary>
        /// <returns>A TraverseMarker to be used with TraverseP()</returns>
        public PTraverse BeginTraverseP(GeometryBase geometry)
        {
            if (P == null)
            {
                throw new CannotTraverseP();
            }

            return new PTraverse(this, geometry);
        }
    }
}

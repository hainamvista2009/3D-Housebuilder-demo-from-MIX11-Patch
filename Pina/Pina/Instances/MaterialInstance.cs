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
using Pina.Core;

namespace Pina.Instances
{
    public class MaterialInstance :Instance
    {
        /// <summary>
        /// Binds values to uniform inputs of a shader or binds values to effect parameters upon instantiation.
        /// </summary>
        public class Bind
        {
            public string Semantic { get; private set; }
            public string Target { get; private set; }

            public Bind(XElement root)
            {
                if (root.Name != Xml.NS + "bind")
                {
                    throw new InvalidElementName(root.Name.ToString());
                }

                Semantic = root.Attribute("semantic") == null ? null : root.Attribute("semantic").Value;
                Target = root.Attribute("target") == null ? null : root.Attribute("target").Value;

                if (Semantic == null)
                {
                    throw new MissingAttribute("semantic", "<bind>");
                }
                else if (Target == null)
                {
                    throw new MissingAttribute("target", "<bind>");
                }
            }
        }

        /// <summary>
        /// Binds geometry vertex inputs to effect vertex inputs upon instantiation.
        /// </summary>
        public class BindVertextInput
        {
            public string Semantic { get; private set; }
            public SemanticType.SemanticTypes InputSemantic { get; private set; }
            public string InputSet { get; private set; }

            public BindVertextInput(XElement root)
            {
                if (root.Name != Xml.NS + "bind_vertex_input")
                {
                    throw new InvalidElementName(root.Name.ToString());
                }

                Semantic = root.Attribute("semantic") == null ? null : root.Attribute("semantic").Value;

                string semanticAttrName = root.Attribute("input_semantic") == null ? null : root.Attribute("input_semantic").Value;

                if (semanticAttrName != null)
                {
                    if (SemanticType.MapFromString.ContainsKey(semanticAttrName))
                    {
                        InputSemantic = SemanticType.MapFromString[semanticAttrName];
                    }
                    else
                    {
                        InputSemantic = SemanticType.SemanticTypes.Unknown;
                    }
                }
                else
                {
                    throw new MissingAttribute("input_semantic", "<bind>");
                }

                InputSet = root.Attribute("input_set") == null ? null : root.Attribute("input_set").Value;

                if (Semantic == null)
                {
                    throw new MissingAttribute("semantic", "<bind_vertext_input>");
                }
            }
        }

        public override string ElementName
        {
            get
            {
                return "instance_material";
            }
        }

        /// <summary>
        /// The URI of the location of the <material> element to instantiate.
        /// </summary>
        public string Target { get; private set; }

        /// <summary>
        /// Which symbol defined from within the geometry this material binds to.
        /// </summary>
        public string Symbol { get; private set; }

        public Bind BindValues { get; private set; }
        public BindVertextInput BindVertexInputValues { get; private set; }

        public MaterialInstance(XElement root)
            : base(root, false /* no url */)
        {
            Target = root.Attribute("target") == null ? null : root.Attribute("target").Value;
            Symbol = root.Attribute("symbol") == null ? null : root.Attribute("symbol").Value;

            if (Target == null)
            {
                throw new MissingAttribute("target", ElementName);
            }
            else if (Symbol == null)
            {
                throw new MissingAttribute("symbol", ElementName);
            }

            // trim the # off the sourcename
            Target = Target.TrimStart('#');

            if (root.Element(Xml.NS + "bind") != null)
            {
                BindValues = new Bind(root.Element(Xml.NS + "bind"));
            }

            if (root.Element(Xml.NS + "bind_vertex_input") != null)
            {
                BindVertexInputValues = new BindVertextInput(root.Element(Xml.NS + "bind_vertex_input"));
            }
        }
    }
}

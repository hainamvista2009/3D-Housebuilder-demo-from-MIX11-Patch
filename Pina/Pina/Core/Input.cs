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

namespace Pina.Core
{
    public class Input
    {
        public int Offset { get; private set; }
        public Pina.Core.SemanticType.SemanticTypes Semantic { get; private set; }

        public string SourceName { get; private set; }

        public Input(XElement root)
        {
            Offset = root.Attribute("offset") == null ? 0 : int.Parse(root.Attribute("offset").Value);
            SourceName = root.Attribute("source") == null ? null : root.Attribute("source").Value;

            // trim the # off the sourcename

            SourceName = SourceName.TrimStart('#');

            string semanticAttrName = root.Attribute("semantic") == null ? null : root.Attribute("semantic").Value;

            if (semanticAttrName == null)
            {
                throw new MissingAttribute("semantic", "<input>");
            }

            if (SemanticType.MapFromString.ContainsKey(semanticAttrName))
            {
                Semantic = SemanticType.MapFromString[semanticAttrName];
            }
            else
            {
                Semantic = SemanticType.SemanticTypes.Unknown;
            }
        }
    }
}

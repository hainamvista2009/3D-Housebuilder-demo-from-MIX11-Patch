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

namespace Pina.Core.ValueCollections
{
    public class Accessor
    {
        public enum AccessorType
        {
            ST,
            XYZ,
            UV,
            Unknown
        }

        public int Offset { get; private set; }
        public string Source { get; private set; }
        public AccessorType Type { get; private set; }

        /// <summary>
        /// The number of groupings of values.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// The number in each grouping of values.
        /// </summary>
        public int Stride { get; private set; }

        public Accessor(XElement accessor)
        {
            int offset;
            int accessorCount;
            string source;
            int stride;
            Dictionary<string, string> ParamNameToType = new Dictionary<string, string>();

            // parse offset attribute
            if (accessor.Attribute("offset") == null)
            {
                Offset = 0;
            }
            else if (!int.TryParse(accessor.Attribute("offset").Value, out offset))
            {
                throw new InvalidAttribute("offset", "<accessor>");
            }
            else
            {
                Offset = offset;
            }

            // parse count attribute into "groupings"

            if ((accessor.Attribute("count") == null) || !int.TryParse(accessor.Attribute("count").Value, out accessorCount))
            {
                throw new InvalidAttribute("count", "<accessor>");
            }
            else
            {
                Count = accessorCount;
            }

            // parse source attribute

            source = accessor.Attribute("source") == null ? null : accessor.Attribute("source").Value;

            if (source == null)
            {
                throw new InvalidAttribute("source", "<accessor>");
            }
            else
            {
                Source = source;
            }

            // parse the stride attribute

            if ((accessor.Attribute("stride") == null) || !int.TryParse(accessor.Attribute("stride").Value, out stride))
            {
                throw new InvalidAttribute("stride", "<accessor>");
            }
            else
            {
                Stride = stride;
            }

            // parse out the params
            foreach (XElement paramXml in accessor.Elements(Xml.NS + "param"))
            {
                string name = paramXml.Attribute("name") == null ? null : paramXml.Attribute("name").Value;
                string type = paramXml.Attribute("type") == null ? null : paramXml.Attribute("type").Value;

                if (name == null)
                {
                    throw new InvalidAttribute("name", "<param>");
                }
                else if (type == null)
                {
                    throw new InvalidAttribute("type", "<param>");
                }

                ParamNameToType.Add(name, type);
            }

            // guess Value class needed to parse the array

            string tmp;
            Type = AccessorType.Unknown;

            if (stride == 2)
            {
                if (ParamNameToType.Count == 2)
                {
                    if (ParamNameToType.TryGetValue("S", out tmp) && (tmp == "float"))
                    {
                        if (ParamNameToType.TryGetValue("T", out tmp) && (tmp == "float"))
                        {
                            Type = AccessorType.ST;
                        }
                    }
                    else
                    {
                        if (ParamNameToType.TryGetValue("U", out tmp) && (tmp == "float"))
                        {
                            if (ParamNameToType.TryGetValue("V", out tmp) && (tmp == "float"))
                            {
                                Type = AccessorType.UV;
                            }
                        }
                    }
                }
            }
            else if (stride == 3)
            {
                if (ParamNameToType.Count == 3)
                {
                    if (ParamNameToType.TryGetValue("X", out tmp) && (tmp == "float"))
                    {
                        if (ParamNameToType.TryGetValue("Y", out tmp) && (tmp == "float"))
                        {
                            if (ParamNameToType.TryGetValue("Z", out tmp) && (tmp == "float"))
                            {
                                Type = AccessorType.XYZ;
                            }
                        }
                    }
                }
            }
        }
    }
}

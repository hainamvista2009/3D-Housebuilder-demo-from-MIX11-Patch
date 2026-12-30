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
using System.Text;

namespace Pina.Core.Values
{
    public class TextureValue
    {
        public string Texture { get; private set; }
        public string TextCoord { get; private set; }

        public TextureValue(XElement root)
        {
            Texture = root.Attribute("texture") == null ? null : root.Attribute("texture").Value;
            TextCoord = root.Attribute("texcoord") == null ? null : root.Attribute("texcoord").Value;

            if (Texture == null)
            {
                throw new MissingAttribute("texture", root.Name.ToString());
            }
            else if (TextCoord == null)
            {
                throw new MissingAttribute("texcoord", root.Name.ToString());
            }
        }

        public TextureValue(string texture, string textCoord)
        {
            Texture = texture;
            TextCoord = textCoord;
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            TextureValue p = obj as TextureValue;
            if ((System.Object)p == null)
            {
                return false;
            }
            return (Texture == p.Texture) && (TextCoord == p.TextCoord);
        }

        public bool Equals(ColorValue p)
        {
            if (p == null)
            {
                return false;
            }

            return Equals((System.Object)p);
        }

        public override int GetHashCode()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(Texture);
            sb.Append("texture");
            sb.Append(TextCoord);
            sb.Append("texcoord");

            return sb.ToString().GetHashCode();
        }
    }
}

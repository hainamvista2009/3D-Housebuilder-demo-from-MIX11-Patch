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
using Pina.Core.Values;
using System.Xml.Linq;
using System.Text;

namespace Pina.Core
{
    public class TextureOrColor
    {
        public ColorValue Color { get; private set; }
        public TextureValue Texture { get; private set; }

        public TextureOrColor(XElement root)
        {
            foreach (XElement child in root.Elements())
            {
                if (child.Name == Xml.NS + "texture")
                {
                    Texture = new TextureValue(child);
                }
                else if (child.Name == Xml.NS + "color")
                {
                    string s = child.Value;

                    if (s == null)
                    {
                        throw new InvalidElementValue(child.Name.ToString());
                    }

                    Color = new ColorValue(root.Name.ToString(), s);
                }
            }
        }

        public TextureOrColor(ColorValue colorValue)
        {
            Color = colorValue;
            Texture = null;
        }

        public TextureOrColor(TextureValue textureValue)
        {
            Color = null;
            Texture = textureValue;
        }

        public override bool Equals(System.Object obj)
        {
            if (obj == null)
            {
                return false;
            }
            TextureOrColor p = obj as TextureOrColor;
            if ((System.Object)p == null)
            {
                return false;
            }

            if (Color != null)
            {
                if (p.Color == null)
                {
                    return false;
                }

                return Color.Equals(p.Color);
            }
            else if (Texture != null)
            {
                if (p.Texture == null)
                {
                    return false;
                }

                return Texture.Equals(p.Texture);
            }
            else
            {
                return false;
            }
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
            if (Color != null)
            {
                return Color.GetHashCode();
            }
            else if (Texture != null)
            {
                return Texture.GetHashCode();
            }
            else
            {
                return base.GetHashCode();
            }
        }
    }
}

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

namespace Pina
{
    public class Document
    {
        public string Version { get; set; }

        public Collection<Asset> Assets { get; private set; }
        public Library Libraries { get; private set; }
        public Scene DocumentScene { get; private set; }

        public Document(XDocument document)
        {
            Version = document.Root.Attribute("version") == null ? null : document.Root.Attribute("version").Value;

            foreach (XElement asset in document.Root.Elements(Xml.NS + "asset"))
            {
                if (Assets == null)
                {
                    Assets = new Collection<Asset>();
                }

                Assets.Add(new Asset(asset));
            }

            // Parse the libraries from the root
            Libraries = new Library(document.Root);

            // Parse the scene

            if (document.Root.Element(Xml.NS + "scene") == null)
            {
                throw new MissingChildElement("<scene>", "<COLLADA>");
            }
            else
            {
                DocumentScene = (new Scene(document.Root.Element(Xml.NS + "scene")));
            }
        }
    }
}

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

namespace Pina.AssetChildren
{
    public class Contributor
    {
        public string Author { get; set; }
        public string AuthorEmail { get; set; }
        public string AuthorWebSite { get; set; }
        public string AuthoringTool { get; set; }
        public string Comments { get; set; }
        public string Copyright { get; set; }

        public Contributor(XElement doc)
        {
            Author = doc.Element(Xml.NS + "author") == null ? null : doc.Element(Xml.NS + "author").Value;
            AuthoringTool = doc.Element(Xml.NS + "authoring_tool") == null ? null : doc.Element(Xml.NS + "authoring_tool").Value;
            Comments = doc.Element(Xml.NS + "comments") == null ? null : doc.Element(Xml.NS + "comments").Value;
            Copyright = doc.Element(Xml.NS + "copyright") == null ? null : doc.Element(Xml.NS + "copyright").Value;

            //TODO source_data xs:anyURI
        }
    }
}

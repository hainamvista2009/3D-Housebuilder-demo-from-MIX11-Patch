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
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Linq;
using Pina.AssetChildren;

namespace Pina
{
    public class Asset
    {
        public Collection<Contributor> Contributors { get; set; }

        public DateTime Created { get; set; }
        public string Keywords { get; set; }
        public DateTime Modified { get; set; }
        public string Revision { get; set; }
        public string Subject { get; set; }
        public string Title { get; set; }

        //TODO:
        //unit
        //up_axis

        public Asset(XElement document)
        {
            foreach (XElement contrib in document.Elements(Xml.NS + "contributor"))
            {
                if (Contributors == null)
                {
                    Contributors = new Collection<Contributor>();
                }

                Contributors.Add(new Contributor(contrib));
            }

            if (document.Element(Xml.NS + "created") != null)
            {
                Created = Xml.ParseDate(document.Element(Xml.NS + "created").Value);
            }

            Keywords = document.Element(Xml.NS + "keywords") == null ? null : document.Element(Xml.NS + "keywords").Value;

            if (document.Element(Xml.NS + "modified") != null)
            {
                Modified = Xml.ParseDate(document.Element(Xml.NS + "modified").Value);
            }

            Revision = document.Element(Xml.NS + "revision") == null ? null : document.Element(Xml.NS + "revision").Value;
            Subject = document.Element(Xml.NS + "subject") == null ? null : document.Element(Xml.NS + "subject").Value;
            Title = document.Element(Xml.NS + "title") == null ? null : document.Element(Xml.NS + "title").Value;
        }
    }
}

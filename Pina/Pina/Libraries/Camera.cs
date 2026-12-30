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
using Pina;

namespace Pina.Libraries
{
    public class Camera
    {
        public class OpticsInfo
        {
            public class PerspectiveInfo
            {
                public double XFov { get; private set; }
                public double YFov { get; private set; }
                public double AspectRatio { get; private set; }
                public double ZNear { get; private set; }
                public double ZFar { get; private set; }

                public PerspectiveInfo(XElement root)
                {
                    bool haveYFov = false;
                    bool haveXFov = false;
                    double tmpDbl;
                    if (root.Name != Xml.NS + "perspective")
                    {
                        throw new InvalidElementName(root.Name.ToString());
                    }

                    //<yfov>37.8493</yfov>
                    if ((root.Element(Xml.NS + "yfov") != null) && (double.TryParse(root.Element(Xml.NS + "yfov").Value, out tmpDbl)))
                    {
                        YFov = tmpDbl;
                        haveYFov = true;
                    }

                    //<xfov>37.8493</xfov>
                    if ((root.Element(Xml.NS + "xfov") != null) && (double.TryParse(root.Element(Xml.NS + "xfov").Value, out tmpDbl)))
                    {
                        XFov = tmpDbl;
                        haveXFov = true;
                    }

                    //<aspect_ratio>1</aspect_ratio>

                    if ((root.Element(Xml.NS + "aspect_ratio") != null) && (double.TryParse(root.Element(Xml.NS + "aspect_ratio").Value, out tmpDbl)))
                    {
                        AspectRatio = tmpDbl;
                    }

                    //<znear>10</znear>

                    if ((root.Element(Xml.NS + "znear") == null) || (!double.TryParse(root.Element(Xml.NS + "znear").Value, out tmpDbl)))
                    {
                        throw new MissingChildElement("<znear>", "<perspective>");
                    }
                    else
                    {
                        ZNear = tmpDbl;
                    }

                    //<zfar>1000</zfar>

                    if ((root.Element(Xml.NS + "zfar") == null) || (!double.TryParse(root.Element(Xml.NS + "zfar").Value, out tmpDbl)))
                    {
                        throw new MissingChildElement("<zfar>", "<perspective>");
                    }
                    else
                    {
                        ZFar = tmpDbl;
                    }

                    if ((haveXFov == false) && (haveYFov == false))
                    {
                        throw new MissingChildElement("<xfov> or <yfov>", "<perspective>");
                    }
                }
            }

            // Perspective (Common Profile)
            public PerspectiveInfo Perspective { get; private set; }

            public OpticsInfo(XElement root)
            {
                //<technique_common>/<perspective>

                if (root.Name != Xml.NS + "optics")
                {
                    throw new InvalidElementName(root.Name.ToString());
                }

                if ((root.Element(Xml.NS + "technique_common") != null) && (root.Element(Xml.NS + "technique_common").Element(Xml.NS + "perspective") != null))
                {
                    Perspective = new PerspectiveInfo((root.Element(Xml.NS + "technique_common").Element(Xml.NS + "perspective")));
                }
            }
        }

        public string Name { get; private set; }
        public string Id { get; private set; }
        public OpticsInfo Optics { get; set; }

        public Camera(XElement root)
        {
            //<camera id="PerspCamera" name="PerspCamera">

            if (root.Name != Xml.NS + "camera")
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;
            Name = root.Attribute("name") == null ? null : root.Attribute("name").Value; // may be null

            if (Id == null)
            {
                throw new MissingAttribute("id", "<camera>");
            }

            if (root.Element(Xml.NS + "optics") == null)
            {
                throw new MissingChildElement("<optics>", "<camera>");
            }

            Optics = new OpticsInfo(root.Element(Xml.NS + "optics"));
        }

    }
}

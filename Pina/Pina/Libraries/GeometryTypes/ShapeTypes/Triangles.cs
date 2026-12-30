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

namespace Pina.Libraries.GeometryTypes.ShapeTypes
{
    public class Triangles
        : ShapeBase
    {
        override public string ElementName
        {
            get
            {
                // Note to override you should include the namespace
                return "triangles";
            }
        }


        public Triangles(XElement root)
            : base(root)
        {

        }
    }
}

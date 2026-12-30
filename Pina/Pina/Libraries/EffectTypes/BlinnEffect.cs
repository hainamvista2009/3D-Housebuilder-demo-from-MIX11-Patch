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

namespace Pina.Libraries.EffectTypes
{
    public class BlinnEffect
        : Effect
    {
        public BlinnEffect(XElement root)
            : base(root)
        {
            //    <profile_COMMON>
            //        <technique sid="common">

            var technique = root.Element(Xml.NS + "profile_COMMON") == null ? null : (root.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique") == null ? null : root.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique"));

            if (technique == null)
            {
                throw new MissingChildElement("<technique>", "<effect>/<profile_COMMON>");
            }

            // <blinn>
            var blinn = technique.Element(Xml.NS + "blinn");

            if (blinn == null)
            {
                throw new MissingChildElement("<blinn>", "<technique>");
            }

            ParseCommon(blinn);
        }
    }
}

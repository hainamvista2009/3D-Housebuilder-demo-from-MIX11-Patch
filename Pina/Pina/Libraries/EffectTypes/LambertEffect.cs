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
    public class LambertEffect
        : Effect
    {
        public LambertEffect(XElement root)
            : base(root)
        {
            //    <profile_COMMON>
            //        <technique sid="common">

            var technique = root.Element(Xml.NS + "profile_COMMON") == null ? null : (root.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique") == null ? null : root.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique"));

            if (technique == null)
            {
                throw new MissingChildElement("<technique>", "<effect>/<profile_COMMON>");
            }

            // <lambert>
            var lambert = technique.Element(Xml.NS + "lambert");

            if (lambert == null)
            {
                throw new MissingChildElement("<lambert>", "<technique>");
            }

            ParseCommon(lambert);
        }
    }
}

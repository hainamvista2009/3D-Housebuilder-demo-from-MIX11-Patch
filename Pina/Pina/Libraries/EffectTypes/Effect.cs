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
using Pina.Core.Values;
using Pina.Core;
using System.Collections.Generic;
using Pina.Libraries.EffectTypes.TextureParams;

namespace Pina.Libraries
{
    public class Effect
    {
        public enum EffectTypes
        {
            Constant,
            Phong,
            Blinn,
            Lambert,
            Unknown
        }

        // Todo: why are there two defaults?
        public enum OpaqueType
        {
            /// <summary>
            /// (the default): Takes the transparency information from the color’s alpha channel, where the value 1.0 is opaque. 
            /// </summary>
            A_ONE,
            /// <summary>
            /// Takes the transparency information from the color’s red, green, and blue channels, where the value 0.0 is opaque, with each channel modulated independently. 
            /// </summary>
            RGB_ZERO,
            /// <summary>
            ///  (the default): Takes the transparency information from the color’s alpha channel, where the value 0.0 is opaque
            /// </summary>
            A_ZERO,
            /// <summary>
            ///  Takes the transparency information from the color’s red, green, and blue channels, where the value 1.0 is opaque, with each channel modulated independently
            /// </summary>
            RGB_ONE,

            /// <summary>
            /// opaque attribute was not set.
            /// </summary>
            NotSet
        }

        public string Id { get; private set; }
        public string Sid { get; private set; }

        public Dictionary<string, NewParam> NewParams { get; private set; }

        public TextureOrColor Emission { get; private set; }
        public TextureOrColor Ambient { get; private set; }
        public TextureOrColor Diffuse { get; private set; }
        public TextureOrColor Specular { get; private set; }
        public double Shininess { get; private set; }
        public TextureOrColor Reflective { get; private set; }
        public double Reflectivity { get; private set; }
        public TextureOrColor Transparent { get; private set; }
        public OpaqueType TransparentOpaqueType { get; private set; }
        public double Transparcency { get; private set; }
        public double IndexOfRefraction { get; private set; }


        public static EffectTypes GetEffectType(XElement effectRoot)
        {
            EffectTypes effectType = EffectTypes.Unknown;

            var technique = effectRoot.Element(Xml.NS + "profile_COMMON") == null ? null : (effectRoot.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique") == null ? null : effectRoot.Element(Xml.NS + "profile_COMMON").Element(Xml.NS + "technique"));

            if (technique == null)
            {
                throw new MissingChildElement("<technique>", "<effect>/<profile_COMMON>");
            }


            // <phong>
            var phong = technique.Element(Xml.NS + "phong");

            if (phong != null)
            {
                effectType = EffectTypes.Phong;
            }

            // <blinn>
            var blinn = technique.Element(Xml.NS + "blinn");

            if (blinn != null)
            {
                effectType = EffectTypes.Blinn;
            }

            // <lambert>
            var lambert = technique.Element(Xml.NS + "lambert");

            if (lambert != null)
            {
                effectType = EffectTypes.Lambert;
            }

            // <constant>
            var constant = technique.Element(Xml.NS + "constant");

            if (constant != null)
            {
                effectType = EffectTypes.Constant;
            }

            return effectType;
        }

        public Effect(XElement root)
        {
            //<effect id="Blue-fx">
            if (root.Name != Xml.NS + "effect")
            {
                throw new InvalidElementName(root.Name.ToString());
            }

            Id = root.Attribute("id") == null ? null : root.Attribute("id").Value;

            if (Id == null)
            {
                throw new MissingAttribute("id", "<effect>");
            }

            //    <profile_COMMON>

            var profile = root.Element(Xml.NS + "profile_COMMON");

            if (profile == null)
            {
                throw new MissingChildElement("profile_COMMON", "effect");
            }

            //        <technique sid="common">

            var technique = profile.Element(Xml.NS + "technique") == null ? null : profile.Element(Xml.NS + "technique");

            if (technique == null)
            {
                throw new MissingChildElement("<technique>", "<effect>/<profile_COMMON>");
            }

            Sid = technique.Attribute("sid") == null ? null : technique.Attribute("sid").Value;

            // <newparam ...

            foreach (XElement newParamXml in profile.Elements(Xml.NS + "newparam"))
            {
                if (newParamXml.Element(Xml.NS + "sampler2D") != null)
                {
                    Sampler2D sampler2D = new Sampler2D(newParamXml);

                    if (NewParams == null)
                    {
                        NewParams = new Dictionary<string, NewParam>();
                    }

                    NewParams.Add(sampler2D.Sid, sampler2D);
                }
                else if (newParamXml.Element(Xml.NS + "surface") != null)
                {
                    Surface surface = new Surface(newParamXml);

                    if (NewParams == null)
                    {
                        NewParams = new Dictionary<string, NewParam>();
                    }

                    NewParams.Add(surface.Sid, surface);
                }
            }
        }

        internal double ParseFloatElement(string parentElement, string elementValue)
        {
            double returnValue;

            if (!double.TryParse(elementValue, out returnValue))
            {
                throw new InvalidElementValue(parentElement);
            }

            return returnValue;
        }

        internal void ParseCommon(XElement shaderRoot)
        {
            XElement tmpElement;
            string tmpStr;

            // <emission>
            //  <color>0 0 0 1</color>

            tmpElement = shaderRoot.Element(Xml.NS + "emission");

            if (tmpElement != null)
            {
                Emission = new TextureOrColor(tmpElement);
            }

            //<ambient>
            // <color>0 0 0 1</color>

            tmpElement = shaderRoot.Element(Xml.NS + "ambient");

            if (tmpElement != null)
            {
                Ambient = new TextureOrColor(tmpElement);
            }

            //<diffuse>
            //  <color>0.137255 0.403922 0.870588 1</color>

            tmpElement = shaderRoot.Element(Xml.NS + "diffuse");

            if (tmpElement != null)
            {
                Diffuse = new TextureOrColor(tmpElement);
            }

            //<specular>
            //  <color>0.5 0.5 0.5 1</color>

            tmpElement = shaderRoot.Element(Xml.NS + "specular");

            if (tmpElement != null)
            {
                Specular = new TextureOrColor(tmpElement);
            }

            //<shininess>
            //  <float>16</float>

            tmpStr = shaderRoot.Element(Xml.NS + "shininess") == null ? null : (shaderRoot.Element(Xml.NS + "shininess").Element(Xml.NS + "float") == null ? null : shaderRoot.Element(Xml.NS + "shininess").Element(Xml.NS + "float").Value);

            if (tmpStr != null)
            {
                Shininess = ParseFloatElement("<shininess>", tmpStr);
            }

            //<reflective>
            //  <color>0 0 0 1</color>

            tmpElement = shaderRoot.Element(Xml.NS + "reflective");

            if (tmpElement != null)
            {
                Reflective = new TextureOrColor(tmpElement);
            }

            //<reflectivity>
            //  <float>0.5</float>

            tmpStr = shaderRoot.Element(Xml.NS + "reflectivity") == null ? null : (shaderRoot.Element(Xml.NS + "reflectivity").Element(Xml.NS + "float") == null ? null : shaderRoot.Element(Xml.NS + "reflectivity").Element(Xml.NS + "float").Value);

            if (tmpStr != null)
            {
                Reflectivity = ParseFloatElement("<reflectivity>", tmpStr);
            }

            //<transparent>
            //  <color>0 0 0 1</color>

            TransparentOpaqueType = OpaqueType.NotSet;

            XElement transparentXml = shaderRoot.Element(Xml.NS + "transparent");

            if (transparentXml != null)
            {
                Transparent = new TextureOrColor(transparentXml);

                if (transparentXml.Attribute("opaque") != null)
                {
                    OpaqueType opaqueType;

                    if (Enum.TryParse<OpaqueType>(transparentXml.Attribute("opaque").Value, out opaqueType))
                    {
                        TransparentOpaqueType = opaqueType;
                    }
                    else
                    {
                        throw new InvalidAttribute("opaque", "<transparent>");
                    }
                }
            }

            //<transparency>
            //  <float>1</float>

            tmpStr = shaderRoot.Element(Xml.NS + "transparency") == null ? null : (shaderRoot.Element(Xml.NS + "transparency").Element(Xml.NS + "float") == null ? null : shaderRoot.Element(Xml.NS + "transparency").Element(Xml.NS + "float").Value);

            if (tmpStr != null)
            {
                Transparcency = ParseFloatElement("<transparency>", tmpStr);
            }

            //<index_of_refraction>
            //  <float>0</float>

            tmpStr = shaderRoot.Element(Xml.NS + "index_of_refraction") == null ? null : (shaderRoot.Element(Xml.NS + "index_of_refraction").Element(Xml.NS + "float") == null ? null : shaderRoot.Element(Xml.NS + "index_of_refraction").Element(Xml.NS + "float").Value);

            if (tmpStr != null)
            {
                IndexOfRefraction = ParseFloatElement("<index_of_refraction>", tmpStr);
            }
        }

    }
}

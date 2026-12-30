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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Xml.Linq;
using Pina.Libraries;
using Pina.Libraries.EffectTypes;
using Pina.Core.Values;
using Pina.Core;

namespace Pina.Test.Libraries
{
    [TestClass]
    public class TestPhongEffect
    {
        //<effect id="Blue-fx">
        //<profile_COMMON>
        //      <technique sid="common">
        //          <phong>
        //              <emission>
        //                  <color>0 0 0 1</color>
        //              </emission>
        //              <ambient>
        //                  <color>0 0 0 1</color>
        //              </ambient>
        //              <diffuse>
        //                  <color>0.137255 0.403922 0.870588 1</color>
        //              </diffuse>
        //              <specular>
        //                  <color>0.5 0.5 0.5 1</color>
        //              </specular>
        //              <shininess>
        //                  <float>16</float>
        //              </shininess>
        //              <reflective>
        //                  <color>0 0 0 1</color>
        //              </reflective>
        //              <reflectivity>
        //                  <float>0.5</float>
        //              </reflectivity>
        //              <transparent>
        //                  <color>0 0 0 1</color>
        //              </transparent>
        //              <transparency>
        //                  <float>1</float>
        //              </transparency>
        //              <index_of_refraction>
        //                  <float>0</float>
        //              </index_of_refraction>

        XDocument m_Doc1Xml;
        Document m_Document;
        PhongEffect m_Effect;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1Xml = XDocument.Load("TestData/cube.xml"); ;
            m_Document = new Document(m_Doc1Xml);
            m_Effect = (PhongEffect) m_Document.Libraries.Effects["Blue-fx"];
        }

        [TestMethod]
        [Description("Test parsing of phong effects")]
        public void TestPhongLoading()
        {
            Assert.IsNotNull(m_Effect);
        }

        [TestMethod]
        public void TestPhongEmmission()
        {
            //<effect id="Blue-fx">
            //<profile_COMMON>
            //      <technique sid="common">
            //          <phong>
            //              <emission>
            //                  <color>0 0 0 1</color>
            //              </emission>

            Assert.AreEqual(m_Effect.Emission, new TextureOrColor(new ColorValue(0f, 0f, 0f, 1f)));
        }

        [TestMethod]
        public void TestPhongAmbient()
        {
            //              <ambient>
            //                  <color>0 0 0 1</color>
            //              </ambient>

            Assert.AreEqual(m_Effect.Ambient, new TextureOrColor(new ColorValue( 0f, 0f, 0f, 1f )));
        }

        [TestMethod]
        public void TestPhongDiffuse()
        {
            //              <diffuse>
            //                  <color>0.137255 0.403922 0.870588 1</color>
            //              </diffuse>

            Assert.AreEqual(m_Effect.Diffuse, new TextureOrColor(new ColorValue( 0.137255f, 0.403922f, 0.870588f, 1 )));
        }

        [TestMethod]
        public void TestPhongSpecular()
        {
            //              <specular>
            //                  <color>0.5 0.5 0.5 1</color>
            //              </specular>

            Assert.AreEqual(m_Effect.Specular, new TextureOrColor(new ColorValue( 0.5f, 0.5f, 0.5f, 1f )));
        }

        [TestMethod]
        public void TestPhongShininess()
        {
            //              <shininess>
            //                  <float>16</float>
            //              </shininess>

            Assert.AreEqual(m_Effect.Shininess, 16);
        }

        [TestMethod]
        public void TestPhongReflective()
        {
            //              <reflective>
            //                  <color>0 0 0 1</color>
            //              </reflective>

            Assert.AreEqual(m_Effect.Reflective, new TextureOrColor(new ColorValue( 0f, 0f, 0f, 1f )));
        }

        [TestMethod]
        public void TestPhongReflectivity()
        {
            //              <reflectivity>
            //                  <float>0.5</float>
            //              </reflectivity>

            Assert.AreEqual(m_Effect.Reflectivity, 0.5);
        }

        [TestMethod]
        public void TestPhongTransparent()
        {
            //              <transparent>
            //                  <color>0 0 0 1</color>
            //              </transparent>

            Assert.AreEqual(m_Effect.Transparent, new TextureOrColor(new ColorValue( 0, 0, 0, 1 )));
        }

        [TestMethod]
        public void TestPhongTransparency()
        {
            //              <transparency>
            //                  <float>1</float>
            //              </transparency>

            Assert.AreEqual(m_Effect.Transparcency, 1);
        }

        [TestMethod]
        public void TestPhongIndexOfRefraction()
        {
            //              <index_of_refraction>
            //                  <float>0</float>
            //              </index_of_refraction>

            Assert.AreEqual(m_Effect.IndexOfRefraction, 0);
        }
    }
}

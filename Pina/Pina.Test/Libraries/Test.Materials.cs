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

namespace Pina.Test.Libraries
{
    [TestClass]    
    public class TestMaterials
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/cube.xml"); ;
        }

        [TestMethod]
        [Description("Test parsing various camera elements")]
        public void TestMaterialsParsing()
        {
            Material material;
            foreach (XElement materialXml in m_Doc1.Root.Element(Xml.NS + "library_materials").Elements(Xml.NS + "camera"))
            {
                material = new Material(materialXml);
                Assert.AreNotEqual(material, null);
            }
        }


        [TestMethod]
        [Description("Test material availablity in the library by parsing the whole document")]
        public void TestMaterialLibrary()
        {
            Document document = new Document(m_Doc1);

            //<material id="Blue" name="Blue">
            //    <instance_effect url="#Blue-fx"/>
            //</material>

            Material material = document.Libraries.Materials["Blue"];

            Assert.AreEqual(material.Id, "Blue");
            Assert.AreEqual(material.Name, "Blue");
            Assert.AreEqual(material.Effect.Url, "Blue-fx");
        }
    }
}

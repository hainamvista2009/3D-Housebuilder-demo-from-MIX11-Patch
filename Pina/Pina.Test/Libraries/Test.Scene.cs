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
    public class TestScene
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/cube.xml"); ;
        }

        [TestMethod]
        [Description("Test scene availablity in the library by parsing the whole document")]
        public void TestSceneLibrary()
        {

            Document document = new Document(m_Doc1);

            //<scene>
            //    <instance_visual_scene url="#VisualSceneNode"/>
            //</scene>

            Assert.IsNotNull(document.DocumentScene);
            Assert.IsNotNull(document.DocumentScene.Instances);
            Assert.AreEqual(document.DocumentScene.Instances[0].Url, "VisualSceneNode");
        }
    }
}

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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pina.Libraries;
using Pina.Libraries.VisualSceneTypes;

namespace Pina.Test.Libraries
{
    [TestClass]
    //Test loading in a more complicated file
    public class TestHat
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/hat.xml"); ;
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
            Assert.AreEqual(document.DocumentScene.Instances[0].Url, "visual_scenes_0");
        }

        [TestMethod]
        [Description("Test visual scenes library")]
        public void TestLibraryVisualScenes()
        {
            Document document = new Document(m_Doc1);

			// <node id="Scene_Root">
            VisualScene visualScene = document.Libraries.VisualScenes["visual_scenes_0"];

            Assert.IsNotNull(visualScene);
            Assert.AreEqual(visualScene.Id, "visual_scenes_0");

            Assert.AreEqual(visualScene.Nodes[0].Id, "Scene_Root");

            //<translate sid="translation">0.000000 0.000000 0.000000</translate>

            Transformation trans = visualScene.Nodes[0].Transformations[0];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Translate)trans).Sid, "translation");
            Assert.AreEqual(((Translate)trans).Offset[0], 0.000000);
            Assert.AreEqual(((Translate)trans).Offset[1], 0.000000);
            Assert.AreEqual(((Translate)trans).Offset[2], 0.000000);

            //<rotate sid="rotation_z">0.000000 0.000000 1.000000 0.000000</rotate>

            trans = visualScene.Nodes[0].Transformations[1];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotation_z");
            Assert.AreEqual(((Rotate)trans).Values[0], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[1], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[2], 1.000000);
            Assert.AreEqual(((Rotate)trans).Values[3], 0.000000);

            //<rotate sid="rotation_y">0.000000 1.000000 0.000000 0.000000</rotate>

            trans = visualScene.Nodes[0].Transformations[2];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotation_y");
            Assert.AreEqual(((Rotate)trans).Values[0], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[1], 1.000000);
            Assert.AreEqual(((Rotate)trans).Values[2], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[3], 0.000000);

            //<rotate sid="rotation_x">1.000000 0.000000 0.000000 0.000000</rotate>

            trans = visualScene.Nodes[0].Transformations[3];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotation_x");
            Assert.AreEqual(((Rotate)trans).Values[0], 1.000000);
            Assert.AreEqual(((Rotate)trans).Values[1], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[2], 0.000000);
            Assert.AreEqual(((Rotate)trans).Values[3], 0.000000);

            //<scale sid="scale">1.000000 1.000000 1.000000</scale>

            trans = visualScene.Nodes[0].Transformations[4];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Scale)trans).Sid, "scale");
            Assert.AreEqual(((Scale)trans).Factor[0], 1.000000);
            Assert.AreEqual(((Scale)trans).Factor[1], 1.000000);
            Assert.AreEqual(((Scale)trans).Factor[2], 1.000000);

            Assert.AreEqual(visualScene.Nodes[0].Children.Count, 3);

            Assert.AreEqual(visualScene.Nodes[0].Children[0].Id, "Camera_Root");
            Assert.AreEqual(visualScene.Nodes[0].Children[1].Id, "light");
            Assert.AreEqual(visualScene.Nodes[0].Children[2].Id, "Hat");
        }

    }
}

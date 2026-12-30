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
    public class TestCameras
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/cube.xml"); ;
        }

        [TestMethod]
        [Description("Test parsing various camera elements")]
        public void TestCameraParsing()
        {
            Camera camera;
            foreach (XElement cameraXml in m_Doc1.Root.Element(Xml.NS + "library_cameras").Elements(Xml.NS + "camera"))
            {
                camera = new Camera(cameraXml);
                Assert.AreNotEqual(camera, null);
            }
        }

        [TestMethod]
        [Description("Test camera availablity in the library by parsing the whole document")]
        public void TestCameraLibrary()
        {

            Document document = new Document(m_Doc1);

            //<camera id="PerspCamera" name="PerspCamera">
            //    <optics>
            //        <technique_common>
            //            <perspective>
            //                <yfov>37.8493</yfov>
            //                <aspect_ratio>1</aspect_ratio>
            //                <znear>10</znear>
            //                <zfar>1000</zfar>
            //            </perspective>
            //        </technique_common>
            //    </optics>
            //</camera>

            Camera camera = document.Libraries.Cameras["PerspCamera"];

            Assert.AreEqual(camera.Id, "PerspCamera");
            Assert.AreEqual(camera.Name, "PerspCamera");

            Assert.AreEqual(camera.Optics.Perspective.YFov, 37.8493);
            Assert.AreEqual(camera.Optics.Perspective.AspectRatio, 1);
            Assert.AreEqual(camera.Optics.Perspective.ZNear, 10);
            Assert.AreEqual(camera.Optics.Perspective.ZFar, 1000);

            //<camera id="testCameraShape" name="testCameraShape">
            //    <optics>
            //        <technique_common>
            //            <perspective>
            //                <yfov>37.8501</yfov>
            //                <aspect_ratio>1</aspect_ratio>
            //                <znear>0.01</znear>
            //                <zfar>1000</zfar>
            //            </perspective>
            //        </technique_common>
            //    </optics>
            //</camera>

            camera = document.Libraries.Cameras["testCameraShape"];

            Assert.AreEqual(camera.Id, "testCameraShape");
            Assert.AreEqual(camera.Name, "testCameraShape");

            Assert.AreEqual(camera.Optics.Perspective.YFov, 37.8501);
            Assert.AreEqual(camera.Optics.Perspective.AspectRatio, 1);
            Assert.AreEqual(camera.Optics.Perspective.ZNear, 0.01);
            Assert.AreEqual(camera.Optics.Perspective.ZFar, 1000);
        }
    }
}

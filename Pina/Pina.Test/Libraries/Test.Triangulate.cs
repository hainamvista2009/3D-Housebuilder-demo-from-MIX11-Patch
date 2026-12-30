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
using Pina.Libraries.GeometryTypes;
using Pina.Core;
using Pina.Core.ValueCollections;

namespace Pina.Test.Libraries
{
    [TestClass]
    //Test loading in a more complicated file
    public class TestTriangulate
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/triangulate.xml"); ;
        }

        [TestMethod]
        [Description("Test geometries library - since triangulate.xml has triangles")]
        public void TestLibraryGeometries()
        {
            Document document = new Document(m_Doc1);

			// <node id="Scene_Root">
            Mesh mesh = (Mesh) document.Libraries.Geometries["boyShape-lib"];

            Assert.IsNotNull(mesh);
            Assert.AreEqual(mesh.Id, "boyShape-lib");

            Assert.AreEqual(mesh.Id, "boyShape-lib");
            Assert.AreEqual(mesh.Name, "boyShape" );

            Source source = mesh.Sources["boyShape-lib-positions"];
 
        }

        [TestMethod]
        [Description("Test mesh <source> element parsing")]
        public void TestMeshGeometrySource()
        {
            Document document = new Document(m_Doc1);

            // <node id="Scene_Root">
            Mesh mesh = (Mesh)document.Libraries.Geometries["boyShape-lib"];

            Assert.IsNotNull(mesh);
            Assert.AreEqual(mesh.Id, "boyShape-lib");

            Assert.AreEqual(mesh.Id, "boyShape-lib");
            Assert.AreEqual(mesh.Name, "boyShape");

            Source source = mesh.Sources["boyShape-lib-positions"];

            Assert.AreEqual(source.Id, "boyShape-lib-positions");
            Assert.AreEqual(source.Name, "position");

            Assert.AreEqual(((FloatXYZValueCollection)source.Values).XYZValues.Count, 2619);

            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[0], new Core.Values.FloatXYZValue(0.086003f, 4.32303f, 0.106513f));
            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[1], new Core.Values.FloatXYZValue(-0.08717f, 4.32303f, 0.106513f));
            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[2618], new Core.Values.FloatXYZValue(4.51513f, 6.78542f, -0.504035f));


            source = mesh.Sources["boyShape-lib-normals"];

            Assert.AreEqual(source.Id, "boyShape-lib-normals");
            Assert.AreEqual(source.Name, "normal");

            Assert.AreEqual(((FloatXYZValueCollection)source.Values).XYZValues.Count, 3159);

            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[0], new Core.Values.FloatXYZValue(0f, -0.920403f, -0.39097f));
            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[1], new Core.Values.FloatXYZValue(0f, -0.920403f, -0.39097f));
            Assert.Equals(((FloatXYZValueCollection)source.Values).XYZValues[3158], new Core.Values.FloatXYZValue(-0.994006f, 0.020506f, 0.107385f));

            source = mesh.Sources["boyShape-lib-map1"];

            Assert.AreEqual(source.Id, "boyShape-lib-map1");
            Assert.AreEqual(source.Name, "map1");

            Assert.AreEqual(((FloatSTValueCollection)source.Values).STValues.Count, 3222);

            Assert.Equals(((FloatSTValueCollection)source.Values).STValues[0], new Core.Values.FloatSTValue(0.954698f, 0.784968f));
            Assert.Equals(((FloatSTValueCollection)source.Values).STValues[1], new Core.Values.FloatSTValue(0.95237f, 0.786397f));
            Assert.Equals(((FloatSTValueCollection)source.Values).STValues[3221], new Core.Values.FloatSTValue(0.685166f, 0.871905f));
        }

    }
}

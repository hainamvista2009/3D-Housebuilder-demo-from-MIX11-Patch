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
using Pina.Libraries.GeometryTypes;
using Pina.Libraries.GeometryTypes.ShapeTypes;
using System.Xml.Linq;
using System.Collections.Generic;
using Pina.Core;
using Pina.Instances;
using Pina.Libraries;
using Pina.Core.Values;

namespace Pina.Test.Libraries
{
    [TestClass]
    public class TestBox
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/box.xml"); ;
        }

        [TestMethod]
        [Description("Test simple Cinema4D Collada export")]
        public void TestLibraryGeometries()
        {
            Document document = new Document(m_Doc1);

            // geometry
            Mesh mesh = (Mesh)document.Libraries.Geometries["ID5"];

            Assert.IsNotNull(mesh.Sources["ID6"]);
            Assert.IsNotNull(mesh.Sources["ID8"]);
            Assert.IsNotNull(mesh.Sources["ID10"]);
            Assert.AreEqual(mesh.Vertices.Id, "ID12");
            Assert.AreEqual(mesh.Vertices.Input.SourceName, "ID6");

            Triangles triangle = (Triangles)mesh.Shapes[0];
            Assert.AreEqual(3, triangle.P[0]);
            Assert.AreEqual(0, triangle.P[1]);
            Assert.AreEqual(0, triangle.P[2]);
            Assert.AreEqual(triangle.P.Count, 12 * 3 * 3);

            //Test enumeration of the P element

            ShapeBase.PTraverse marker = triangle.BeginTraverseP(mesh);

            FloatXYZValue xyzValue;
            FloatSTValue stValue;
            Dictionary<SemanticType.SemanticTypes, ValueBase> valueMap;

            valueMap = marker.Next();
            Assert.AreEqual(valueMap.Keys.Count, 3);
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Vertex];
            Assert.AreEqual(xyzValue, new FloatXYZValue(100, 100, 100));
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Normal];
            Assert.AreEqual(xyzValue, new FloatXYZValue(0, 0, 1));
            stValue = (FloatSTValue)valueMap[SemanticType.SemanticTypes.TexCoord];
            Assert.AreEqual(stValue, new FloatSTValue(0, 1));

            valueMap = marker.Next();
            Assert.AreEqual(valueMap.Keys.Count, 3);
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Vertex];
            Assert.AreEqual(xyzValue, new FloatXYZValue(-100, 100, 100));
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Normal];
            Assert.AreEqual(xyzValue, new FloatXYZValue(0, 0, 1));
            stValue = (FloatSTValue)valueMap[SemanticType.SemanticTypes.TexCoord];
            Assert.AreEqual(stValue, new FloatSTValue(0, 1));

            valueMap = marker.Next();
            Assert.AreEqual(valueMap.Keys.Count, 3);
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Vertex];
            Assert.AreEqual(xyzValue, new FloatXYZValue(-100, -100, 100));
            xyzValue = (FloatXYZValue)valueMap[SemanticType.SemanticTypes.Normal];
            Assert.AreEqual(xyzValue, new FloatXYZValue(0, 0, 1));
            stValue = (FloatSTValue)valueMap[SemanticType.SemanticTypes.TexCoord];
            Assert.AreEqual(stValue, new FloatSTValue(0, 1));

            // access it 33 more times to make sure we have all the values

            for (int i = 0; i < 33; i++)
            {
                Assert.IsNotNull(marker.Next());
            }

            Assert.IsNull(marker.Next());
        }

        [TestMethod]
        [Description("Test simple Cinema4D Collada export's node elements")]
        public void TestLibraryVisualSceneNodes()
        {
            Document document = new Document(m_Doc1);

            // geometry
            VisualScene visualScene = (VisualScene)document.Libraries.VisualScenes["ID3"];

            Node node = (Node)visualScene.Nodes[0];

            Assert.AreEqual(node.Id, "ID4");
            Assert.AreEqual(node.Name, "Cube");

            GeometryInstance geometryInstance = (GeometryInstance) node.Instances[0];

            Assert.AreEqual(geometryInstance.MaterialInstances[0].Symbol, "Material1");
            Assert.AreEqual(geometryInstance.MaterialInstances[0].Target, "ID1");
            Assert.AreEqual(geometryInstance.MaterialInstances[0].BindVertexInputValues.Semantic, "UVSET0");
            Assert.AreEqual(geometryInstance.MaterialInstances[0].BindVertexInputValues.InputSemantic, SemanticType.SemanticTypes.TexCoord);
            Assert.AreEqual(geometryInstance.MaterialInstances[0].BindVertexInputValues.InputSet, "0");

        }
    }
}

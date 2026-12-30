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
using Microsoft.Silverlight.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Xml.Linq;
using Pina.Libraries.GeometryTypes;
using Pina.Core;
using Pina.Libraries.GeometryTypes.ShapeTypes;
using Pina.Core.ValueCollections;

namespace Pina.Test.Libraries.GeometryTypes
{
    [TestClass]
    public class TestMesh
    {
        XElement m_Doc1Root;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1Root = XDocument.Load("TestData/cube.xml").Root; ;
        }

        [TestMethod]
        [Description("Test loading a mesh from XML and make sure the name and id get parsed correctly")]
        public void TestMeshLoading()
        {
            Mesh mesh = new Mesh(m_Doc1Root.Element(Xml.NS + "library_geometries").Element(Xml.NS + "geometry"));

            Assert.AreNotEqual(mesh, null);

            Assert.AreEqual(mesh.Id, "box-lib");
            Assert.AreEqual(mesh.Name, "box");
        }

        [TestMethod]
        [Description("Test mesh <source> element parsing")]
        public void TestMeshSourceParsing()
        {
            Mesh mesh = new Mesh(m_Doc1Root.Element(Xml.NS + "library_geometries").Element(Xml.NS + "geometry"));

            Assert.IsTrue(mesh.Sources.ContainsKey("box-lib-positions"));

            Core.Source source = mesh.Sources["box-lib-positions"];

            FloatXYZValueCollection floatValues = (FloatXYZValueCollection)source.Values;

            Assert.Equals(floatValues.XYZValues[0], new Core.Values.FloatXYZValue(-50, 50, 50));
            Assert.Equals(floatValues.XYZValues[1], new Core.Values.FloatXYZValue(50, 50, 50));
            Assert.Equals(floatValues.XYZValues[2], new Core.Values.FloatXYZValue(-50, -50, 50));
            Assert.Equals(floatValues.XYZValues[3], new Core.Values.FloatXYZValue(50, -50, 50));
            Assert.Equals(floatValues.XYZValues[4], new Core.Values.FloatXYZValue(-50, 50, -50));
            Assert.Equals(floatValues.XYZValues[5], new Core.Values.FloatXYZValue(50, 50, -50));
            Assert.Equals(floatValues.XYZValues[6], new Core.Values.FloatXYZValue(-50, -50, -50));
            Assert.Equals(floatValues.XYZValues[7], new Core.Values.FloatXYZValue(50, -50, -50));

            Assert.IsTrue(mesh.Sources.ContainsKey("box-lib-normals"));

            source = mesh.Sources["box-lib-normals"];
            floatValues = (FloatXYZValueCollection)source.Values;

            Assert.Equals(floatValues.XYZValues[0], new Core.Values.FloatXYZValue(0, 0, 1));
            Assert.Equals(floatValues.XYZValues[1], new Core.Values.FloatXYZValue(0, 0, 1));
            Assert.Equals(floatValues.XYZValues[2], new Core.Values.FloatXYZValue(0, 0, 1));
            Assert.Equals(floatValues.XYZValues[3], new Core.Values.FloatXYZValue(0, 0, 1));
            Assert.Equals(floatValues.XYZValues[4], new Core.Values.FloatXYZValue(0, 1, 0));
            Assert.Equals(floatValues.XYZValues[5], new Core.Values.FloatXYZValue(0, 1, 0));
            Assert.Equals(floatValues.XYZValues[6], new Core.Values.FloatXYZValue(0, 1, 0));
            Assert.Equals(floatValues.XYZValues[7], new Core.Values.FloatXYZValue(0, 1, 0));
            Assert.Equals(floatValues.XYZValues[8], new Core.Values.FloatXYZValue(0, -1, 0));
            Assert.Equals(floatValues.XYZValues[9], new Core.Values.FloatXYZValue(0, -1, 0));
            Assert.Equals(floatValues.XYZValues[10], new Core.Values.FloatXYZValue(0, -1, 0));
            Assert.Equals(floatValues.XYZValues[11], new Core.Values.FloatXYZValue(0, -1, 0));
            Assert.Equals(floatValues.XYZValues[12], new Core.Values.FloatXYZValue(-1, 0, 0));
            Assert.Equals(floatValues.XYZValues[13], new Core.Values.FloatXYZValue(-1, 0, 0));
            Assert.Equals(floatValues.XYZValues[14], new Core.Values.FloatXYZValue(-1, 0, 0));
            Assert.Equals(floatValues.XYZValues[15], new Core.Values.FloatXYZValue(-1, 0, 0));
            Assert.Equals(floatValues.XYZValues[16], new Core.Values.FloatXYZValue(1, 0, 0));
            Assert.Equals(floatValues.XYZValues[17], new Core.Values.FloatXYZValue(1, 0, 0));
            Assert.Equals(floatValues.XYZValues[18], new Core.Values.FloatXYZValue(1, 0, 0));
            Assert.Equals(floatValues.XYZValues[19], new Core.Values.FloatXYZValue(1, 0, 0));
            Assert.Equals(floatValues.XYZValues[20], new Core.Values.FloatXYZValue(0, 0, -1));
            Assert.Equals(floatValues.XYZValues[21], new Core.Values.FloatXYZValue(0, 0, -1));
            Assert.Equals(floatValues.XYZValues[22], new Core.Values.FloatXYZValue(0, 0, -1));
            Assert.Equals(floatValues.XYZValues[23], new Core.Values.FloatXYZValue(0, 0, -1));
        }

        [TestMethod]
        [Description("Test Vertices parsing")]
        public void TestVerticesParsing()
        {
            Mesh mesh = new Mesh(m_Doc1Root.Element(Xml.NS + "library_geometries").Element(Xml.NS + "geometry"));

            Assert.IsNotNull(mesh);
            Assert.IsNotNull(mesh.Vertices);
            Assert.IsNotNull(mesh.Vertices.Input);

            Assert.Equals(mesh.Vertices.Id, "box-lib-vertices");

            Assert.Equals(mesh.Vertices.Input.Offset, 0);
            Assert.Equals(mesh.Vertices.Input.Semantic, SemanticType.SemanticTypes.Position);
            Assert.Equals(mesh.Vertices.Input.SourceName, "box-lib-positions");
        }

        [TestMethod]
        [Description("Test Polylist parsing")]
        public void TestPolylistParsing()
        {
            Mesh mesh = new Mesh(m_Doc1Root.Element(Xml.NS + "library_geometries").Element(Xml.NS + "geometry"));

            Assert.IsNotNull(mesh);
            Assert.IsNotNull(mesh.Shapes);
            Assert.IsNotNull(mesh.Shapes[0]);

            Assert.Equals(((Polylist)mesh.Shapes[0]).Count, 6);
            Assert.Equals(((Polylist)mesh.Shapes[0]).Material, "BlueSG");

            //<input offset="0" semantic="VERTEX" source="#box-lib-vertices"/>
            Input input = ((Polylist)mesh.Shapes[0]).Inputs[SemanticType.SemanticTypes.Vertex];

            Assert.IsNotNull(input);
            Assert.Equals(input.Offset, 0);
            Assert.Equals(input.Semantic, SemanticType.SemanticTypes.Vertex);
            Assert.Equals(input.SourceName, "box-lib-vertices");

            //<input offset="1" semantic="NORMAL" source="#box-lib-normals"/>
            input = ((Polylist)mesh.Shapes[0]).Inputs[SemanticType.SemanticTypes.Normal];

            Assert.IsNotNull(input);
            Assert.Equals(input.Offset, 1);
            Assert.Equals(input.Semantic, SemanticType.SemanticTypes.Normal);
            Assert.Equals(input.SourceName, "box-lib-normals");
            
            //<vcount>4 4 4 4 4 4</vcount>
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[0], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[1], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[2], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[3], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[4], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).VCount[5], 4);

            //<p>0 0 2 1 3 2 1 3 0 4 1 5 5 6 4 7 6 8 7 9 3 10 2 11 0 12 4 13 6 14 2 15 3 16 7 17 5 18 1 19 5 20 7 21 6 22 4 23</p>

            Assert.Equals(((Polylist)mesh.Shapes[0]).Count, 48);

            Assert.Equals(((Polylist)mesh.Shapes[0]).P[0], 0);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[1], 0);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[2], 2);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[3], 1);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[4], 3);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[5], 2);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[6], 1);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[7], 3);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[8], 0);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[9], 4);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[10], 1);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[11], 5);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[12], 5);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[13], 6);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[14], 4 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[15], 7);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[16], 6);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[17], 8);
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[18], 7 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[19], 9 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[20], 3 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[21], 10); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[22], 2 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[23], 11); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[24], 0 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[25], 12); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[26], 4 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[27], 13); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[28], 6 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[29], 14); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[30], 2 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[31], 15); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[32], 3 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[33], 16); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[34], 7 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[35], 17); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[36], 5 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[37], 18); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[38], 1 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[39], 19); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[40], 5 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[41], 20); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[42], 7 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[43], 21); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[44], 6 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[45], 22); 
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[46], 4 );
            Assert.Equals(((Polylist)mesh.Shapes[0]).P[47], 23);
        }
    }
}
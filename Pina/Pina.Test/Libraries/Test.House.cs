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
using Pina.Libraries.VisualSceneTypes;
using Pina.Libraries;
using Pina.Libraries.EffectTypes;
using Pina.Libraries.GeometryTypes;
using Pina.Libraries.GeometryTypes.ShapeTypes;
using Pina.Core.Values;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Pina.Core;

namespace Pina.Test.Libraries
{
    [TestClass]
    public class TestHouse
    {
        XDocument m_Doc1;

        [TestInitialize]
        public void TestInit()
        {
            m_Doc1 = XDocument.Load("TestData/house.xml"); ;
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
            Assert.AreEqual(document.DocumentScene.Instances[0].Url, "ID9");
        }

        [TestMethod]
        [Description("Test library blinn effect parsing")]
        public void TestEffectLibrary()
        {
            Document document = new Document(m_Doc1);

            BlinnEffect effect = (BlinnEffect) document.Libraries.Effects["ID2"];

            Assert.AreEqual(effect.Diffuse, new TextureOrColor(new ColorValue(0.8f, 0.8f, 0.8f, 1.0f)));
            Assert.AreEqual(effect.Specular, new TextureOrColor(new ColorValue(0.2f, 0.2f, 0.2f, 1f)));
            Assert.AreEqual(effect.Shininess, 0.5);
            Assert.AreEqual(effect.TransparentOpaqueType, Effect.OpaqueType.NotSet);

            effect = (BlinnEffect) document.Libraries.Effects["ID4"];

            Assert.AreEqual(effect.Diffuse, new TextureOrColor(new ColorValue(0.73f, 0.8965f, 1f, 1f)));
            Assert.AreEqual(effect.Reflective, new TextureOrColor(new ColorValue( 1f, 1f, 1f, 1f )));
            Assert.AreEqual(effect.Reflectivity, 1);
            Assert.AreEqual(effect.Transparent, new TextureOrColor(new ColorValue( 1f, 1f, 1f, 1f )));
            Assert.AreEqual(effect.TransparentOpaqueType, Effect.OpaqueType.RGB_ZERO);
            Assert.AreEqual(effect.Transparcency, 0.63);
            Assert.AreEqual(effect.IndexOfRefraction, 1);

            effect = (BlinnEffect) document.Libraries.Effects["ID6"];

            Assert.AreEqual(effect.Diffuse, new TextureOrColor(new ColorValue( 0.2774f, 0.34067f, 0.38f, 1f )));
            Assert.AreEqual(effect.Reflective, new TextureOrColor(new ColorValue( 1f, 1f, 1f, 1f )));
            Assert.AreEqual(effect.Reflectivity, 0.6);

            effect = (BlinnEffect) document.Libraries.Effects["ID8"];

            Assert.AreEqual(effect.Diffuse, new TextureOrColor(new ColorValue( 1f, 1f, 1f, 1f )));
            Assert.AreEqual(effect.Reflective, new TextureOrColor(new ColorValue( 1f, 1f, 1f, 1f )));
            Assert.AreEqual(effect.Reflectivity, 0.02);
        }

        [TestMethod]
        [Description("Test the parsing of some of the nodes in the visual scenes in the library")]
        public void TestLibraryVisualScenes()
        {
            Document document = new Document(m_Doc1);

            // <node id="Scene_Root">
            VisualScene visualScene = document.Libraries.VisualScenes["ID9"];

            Assert.IsNotNull(visualScene);
            Assert.AreEqual(visualScene.Id, "ID9");

            Assert.AreEqual(visualScene.Nodes[0].Id, "ID10");

            Transformation trans = visualScene.Nodes[0].Transformations[0];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Translate)trans).Sid, "translate");
            Assert.AreEqual(((Translate)trans), new Translate(119.05, 196.009, 118.239));

            trans = visualScene.Nodes[0].Transformations[1];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotateY");
            Assert.AreEqual(((Rotate)trans), new Rotate(0, 1, 0, 349));

            trans = visualScene.Nodes[0].Transformations[2];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotateX");
            Assert.AreEqual(((Rotate)trans), new Rotate(1, 0, 0, 0));

            trans = visualScene.Nodes[0].Transformations[3];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Rotate)trans).Sid, "rotateZ");
            Assert.AreEqual(((Rotate)trans), new Rotate(0, 0, 1, 0));

            trans = visualScene.Nodes[0].Transformations[4];
            Assert.IsNotNull(trans);
            Assert.AreEqual(((Scale)trans).Sid, "scale");
            Assert.AreEqual(((Scale)trans), new Scale(1, 1, 1));

            // Examine the children count
            Assert.AreEqual(visualScene.Nodes[0].Children.Count, 15);

            Assert.AreEqual(visualScene.Nodes[0].Children[0].Id, "ID11"  );
            Assert.AreEqual(visualScene.Nodes[0].Children[1].Id, "ID39"  );
            Assert.AreEqual(visualScene.Nodes[0].Children[2].Id, "ID114" );
            Assert.AreEqual(visualScene.Nodes[0].Children[3].Id, "ID189" );
            Assert.AreEqual(visualScene.Nodes[0].Children[4].Id, "ID271" );
            Assert.AreEqual(visualScene.Nodes[0].Children[5].Id, "ID280" );
            Assert.AreEqual(visualScene.Nodes[0].Children[6].Id, "ID289" );
            Assert.AreEqual(visualScene.Nodes[0].Children[7].Id, "ID298" );
            Assert.AreEqual(visualScene.Nodes[0].Children[8].Id, "ID307" );
            Assert.AreEqual(visualScene.Nodes[0].Children[9].Id, "ID316" );
            Assert.AreEqual(visualScene.Nodes[0].Children[10].Id, "ID325" );
            Assert.AreEqual(visualScene.Nodes[0].Children[11].Id, "ID334" );
            Assert.AreEqual(visualScene.Nodes[0].Children[12].Id, "ID343" );
            Assert.AreEqual(visualScene.Nodes[0].Children[13].Id, "ID352" );
            Assert.AreEqual(visualScene.Nodes[0].Children[14].Id, "ID361" );
        }

        [TestMethod]
        [Description("Test library geometries")]
        public void TestLibraryGeometries()
        {
            Document document = new Document(m_Doc1);

            // geometry
            Mesh mesh = (Mesh)document.Libraries.Geometries["ID13"];

            Assert.IsNotNull(mesh.Sources["ID14"]);
            Assert.IsNotNull(mesh.Sources["ID16"]);
            Assert.IsNotNull(mesh.Sources["ID18"]);
            Assert.AreEqual(mesh.Vertices.Id, "ID20");
            Assert.AreEqual(mesh.Vertices.Input.SourceName, "ID14");

            Triangles triangle = (Triangles) mesh.Shapes[0];
            Assert.AreEqual(3, triangle.P[0]);
            Assert.AreEqual(0, triangle.P[1]);
            Assert.AreEqual(0, triangle.P[2]);
            Assert.AreEqual(triangle.P.Count, 12 * 3 * 3);

            // Test the materials in mesh/triangles
            Assert.AreEqual(triangle.Material, "Material1");

            // geometry
            mesh = (Mesh)document.Libraries.Geometries["ID22"];

            Assert.IsNotNull(mesh.Sources["ID23"]);
            Assert.IsNotNull(mesh.Sources["ID25"]);
            Assert.IsNotNull(mesh.Sources["ID27"]);
            Assert.AreEqual(mesh.Vertices.Id, "ID29");
            Assert.AreEqual(mesh.Vertices.Input.SourceName, "ID23");

            triangle = (Triangles)mesh.Shapes[0];
            Assert.AreEqual(3, triangle.P[0]);
            Assert.AreEqual(0, triangle.P[1]);
            Assert.AreEqual(0, triangle.P[2]);
            Assert.AreEqual(triangle.P.Count, 12 * 3 * 3);

            // geometry
            mesh = (Mesh)document.Libraries.Geometries["ID344"];

            Assert.IsNotNull(mesh.Sources["ID345"]);
            Assert.IsNotNull(mesh.Sources["ID347"]);
            Assert.IsNotNull(mesh.Sources["ID349"]);
            Assert.AreEqual(mesh.Vertices.Id, "ID351");
            Assert.AreEqual(mesh.Vertices.Input.SourceName, "ID345");

            triangle = (Triangles)mesh.Shapes[0];
            Assert.AreEqual(3, triangle.P[0]);
            Assert.AreEqual(0, triangle.P[1]);
            Assert.AreEqual(0, triangle.P[2]);
            Assert.AreEqual(triangle.P.Count, 12 * 3 * 3);
        }

        [TestMethod]
        [Description("Test the references to materials in shapes")]
        public void TestShapeMaterials()
        {
            Document document = new Document(m_Doc1);

            // geometry
            Mesh mesh = (Mesh)document.Libraries.Geometries["ID13"];

            Triangles triangle = (Triangles)mesh.Shapes[0];
            // Test the materials in mesh/triangles
            Assert.AreEqual(triangle.Material, "Material1");

            Dictionary<string, Collection<Pina.Instances.MaterialInstance>> materialInstances = new Dictionary<string, Collection<Pina.Instances.MaterialInstance>>();

            foreach (Node node in document.Libraries.VisualScenes["ID9"].Nodes)
            {
                FindMaterialInstances(materialInstances, node);
            }

            Assert.AreEqual(materialInstances["Material1"][0].Target, "ID1");
            Assert.IsNotNull(materialInstances["Material1"][1].Target, "ID3");
            Assert.IsNotNull(materialInstances["Material1"][2].Target, "ID5");
        }

        private void FindMaterialInstances(Dictionary<string, Collection<Pina.Instances.MaterialInstance>> materialInstances, Node node)
        {
            if (node.Instances != null)
            {
                foreach (Pina.Instances.Instance instance in node.Instances)
                {
                    if (instance is Pina.Instances.GeometryInstance)
                    {
                        Pina.Instances.GeometryInstance geometryInstance = (Pina.Instances.GeometryInstance)instance;

                        foreach (Instances.MaterialInstance materialInstance in geometryInstance.MaterialInstances)
                        {
                            Collection<Pina.Instances.MaterialInstance> newDict;

                            if (!materialInstances.ContainsKey(materialInstance.Symbol))
                            {
                                newDict = new Collection<Instances.MaterialInstance>();
                                materialInstances.Add(materialInstance.Symbol, newDict);
                            }
                            else
                            {
                                newDict = materialInstances[materialInstance.Symbol];
                            }

                            // Map symbols to target instances that then map to library_materials after transformations and blends have been applied
                            newDict.Add(materialInstance);
                        }
                    }
                }
            }

            if (node.Children != null)
            {
                foreach (Node children in node.Children)
                {
                    FindMaterialInstances(materialInstances, children);
                }
            }
        }
    }
}

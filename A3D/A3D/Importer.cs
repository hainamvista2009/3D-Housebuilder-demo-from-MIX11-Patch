using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Collections.Generic;
using Pina.Libraries.GeometryTypes;
using System.Xml.Linq;
using Pina.Core.ValueCollections;
using Pina.Libraries.GeometryTypes.ShapeTypes;
using Pina.Core.Values;
using MeshMender;
using System.Diagnostics;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Pina.Libraries.EffectTypes.TextureParams;
using Pina.Instances;

namespace A3D
{
    //public class Vector3
    //{
    //    public float X, Y, Z;
    //}

    //public class Vector2
    //{
    //    public float X, Y;
    //}

    //public class Vertex
    //{
    //    public Vector3 Position = new Vector3();
    //    public Vector3 Normal = new Vector3();
    //    public Vector2 UV = new Vector2();
    //    public Vector3 Tangent = new Vector3();
    //    public Vector3 Binormal = new Vector3();
    //}

    public class Triangles
    {
        public int StartIndex;
        public int Count;
        public string Material;
    }

    public class ConsolidatedMesh
    {
        public List<Vertex> Vertices = new List<Vertex>();
        public List<int> Indices = new List<int>();
        public List<Triangles> Triangles = new List<Triangles>();
        public bool HasNormals = false;
        public bool HasUV = false;

        public void AddVertex(Vertex vtx)
        {
            // Iterate and find any dupes.
            int dupeIndex = -1;
            for(int i = 0; i < Vertices.Count; i++)
            {
                Vertex v = Vertices[i];

                if (v.Position.X == vtx.Position.X &&
                    v.Position.Y == vtx.Position.Y &&
                    v.Position.Z == vtx.Position.Z)
                {
                    dupeIndex = i;
                    if (HasUV)
                    {
                        if (v.UV.X != vtx.UV.X ||
                            v.UV.Y != vtx.UV.Y)
                        {
                            dupeIndex = -1;
                        }
                    }
                    if (HasNormals)
                    {
                        if (v.Normal.X != vtx.Normal.X ||
                            v.Normal.Y != vtx.Normal.Y ||
                            v.Normal.Z != vtx.Normal.Z)
                        {
                            dupeIndex = -1;
                        }
                    }
                    if (dupeIndex != -1)
                    {
                        break;
                    }
                }
            }

            if (dupeIndex != -1)
            {
                Indices.Add(dupeIndex);
            }
            else
            {
                Indices.Add(Vertices.Count);
                Vertices.Add(vtx);
            }
        }
    }

    public class Importer
    {
        static public void Import(Uri colladDocumentUri, XDocument doc, Action<Model> callback)
        {
            Dictionary<GeometryBase, Mesh> meshMap = new Dictionary<GeometryBase, Mesh>();
            Dictionary<Surface, string> surfaceMaterials = new Dictionary<Surface, string>();
            List<Material> materials = new List<Material>();

            Pina.Document pinaDoc = new Pina.Document(doc);
            Model arcModel = new Model(colladDocumentUri);
            

            List<Mesh> arcMeshes = new List<Mesh>();
            foreach(KeyValuePair<string, GeometryBase> entry in pinaDoc.Libraries.Geometries)
            {
                if (entry.Value is Pina.Libraries.GeometryTypes.Mesh)
                {
                    Pina.Libraries.GeometryTypes.Mesh mesh = (Pina.Libraries.GeometryTypes.Mesh)entry.Value;

                    ConsolidatedMesh consolidatedMesh = new ConsolidatedMesh();
                    
                    foreach (ShapeBase shape in mesh.Shapes)
                    {
                        if (shape is Pina.Libraries.GeometryTypes.ShapeTypes.Triangles)
                        {   
                            Pina.Libraries.GeometryTypes.ShapeTypes.Triangles triangleShape = (Pina.Libraries.GeometryTypes.ShapeTypes.Triangles)shape;
                            
                            int vertexStride = triangleShape.Inputs.Count;

                            consolidatedMesh.Triangles.Add(new Triangles { StartIndex = consolidatedMesh.Indices.Count, Count = triangleShape.Count, Material = triangleShape.Material });

                            Pina.Core.Input[] orderedInputs = new Pina.Core.Input[vertexStride];
                            foreach (Pina.Core.SemanticType.SemanticTypes stype in triangleShape.Inputs.Keys)
                            {
                                Pina.Core.Input input = triangleShape.Inputs[stype];
                                orderedInputs[input.Offset] = input;

                                switch (stype)
                                {
                                    case Pina.Core.SemanticType.SemanticTypes.Normal:
                                        consolidatedMesh.HasNormals = true;
                                        break;
                                    case Pina.Core.SemanticType.SemanticTypes.UV:
                                        consolidatedMesh.HasUV = true;
                                        break;
                                }
                            }

                            Vertex currentVertex = null;
                            for (int i = 0; i < triangleShape.P.Count; i++)
                            {
                                int indexValue = triangleShape.P[i];

                                // Each time we complete a stride we create a new vertex.
                                if (i % vertexStride == 0)
                                {
                                    if (currentVertex != null)
                                    {
                                        consolidatedMesh.AddVertex(currentVertex);
                                    }
                                    currentVertex = new Vertex();
                                }
                                
                                Pina.Core.Input input = orderedInputs[i % vertexStride];

                                Pina.Core.Source source;
                                if (!mesh.Sources.TryGetValue(input.SourceName, out source))
                                {
                                    // Check if it's in vertices.
                                    if(mesh.Vertices.Id == input.SourceName)
                                    {
                                        if (mesh.Sources.TryGetValue(mesh.Vertices.Input.SourceName, out source))
                                        {
                                            // do nothing.
                                        }
                                        // TODO: handle this better...
                                    }
                                }

                                if(source != null)
                                {
                                    switch (input.Semantic)
                                    {
                                        case Pina.Core.SemanticType.SemanticTypes.Vertex:
                                            {
                                                FloatXYZValueCollection xyzValues = (FloatXYZValueCollection)source.Values;
                                                FloatXYZValue value = xyzValues.XYZValues[indexValue];
                                                
                                                currentVertex.Position.X = value.X;
                                                currentVertex.Position.Y = value.Y;
                                                currentVertex.Position.Z = value.Z;
                                            }
                                            break;
                                        case Pina.Core.SemanticType.SemanticTypes.TexCoord:
                                        case Pina.Core.SemanticType.SemanticTypes.UV:
                                            {
                                                FloatSTValueCollection stValues = (FloatSTValueCollection)source.Values;
                                                FloatSTValue value = stValues.STValues[indexValue];

                                                currentVertex.UV.X = value.S;
                                                currentVertex.UV.Y = 1-value.T;
                                            }
                                            break;
                                        case Pina.Core.SemanticType.SemanticTypes.Normal:
                                            {
                                                FloatXYZValueCollection xyzValues = (FloatXYZValueCollection)source.Values;
                                                FloatXYZValue value = xyzValues.XYZValues[indexValue];

                                                currentVertex.Normal.X = value.X;
                                                currentVertex.Normal.Y = value.Y;
                                                currentVertex.Normal.Z = value.Z;
                                            }
                                            break;
                                    }
                                }   
                            }

                            if (currentVertex != null)
                            {
                                consolidatedMesh.AddVertex(currentVertex);
                            }

                            MeshMender.MeshMender mender = new MeshMender.MeshMender();
                            List<int> mappingNewToOldVert = new List<int>();

                            //Debug.WriteLine("P: " + consolidatedMesh.Vertices.Count);
                            Console.WriteLine(consolidatedMesh.Vertices.Count);

                            mender.Mend(consolidatedMesh.Vertices, consolidatedMesh.Indices, mappingNewToOldVert, 0.0f, 0.0f, 0.0f, 1.0f, !consolidatedMesh.HasNormals, false, false);

                            Console.WriteLine(consolidatedMesh.Vertices.Count);

                            Mesh arcMesh = new Mesh();
                            
                            // Store a lookup from collada mesh to our mesh.
                            meshMap[mesh] = arcMesh;

                            arcMeshes.Add(arcMesh);

                            arcMesh.VertexData = new float[consolidatedMesh.Vertices.Count * 14];

                            int idx = 0;
                            foreach (Vertex v in consolidatedMesh.Vertices)
                            {
                                arcMesh.VertexData[idx++] = v.Position.X;
                                arcMesh.VertexData[idx++] = v.Position.Y;
                                arcMesh.VertexData[idx++] = v.Position.Z;

                                arcMesh.VertexData[idx++] = v.Normal.X;
                                arcMesh.VertexData[idx++] = v.Normal.Y;
                                arcMesh.VertexData[idx++] = v.Normal.Z;

                                arcMesh.VertexData[idx++] = v.UV.X;
                                arcMesh.VertexData[idx++] = v.UV.Y;

                                arcMesh.VertexData[idx++] = v.Tangent.X;
                                arcMesh.VertexData[idx++] = v.Tangent.Y;
                                arcMesh.VertexData[idx++] = v.Tangent.Z;

                                arcMesh.VertexData[idx++] = v.Binormal.X;
                                arcMesh.VertexData[idx++] = v.Binormal.Y;
                                arcMesh.VertexData[idx++] = v.Binormal.Z;
                            }

                            arcMesh.IndexData = consolidatedMesh.Indices.ToArray();
                            arcMesh.IndexElementSize = IndexElementSize.ThirtyTwoBits;

                            arcMesh.Surfaces = new Surface[consolidatedMesh.Triangles.Count];

                            for(int i = 0; i < consolidatedMesh.Triangles.Count; i++)
                            {
                                Triangles tris = consolidatedMesh.Triangles[i];
                                Surface surface = new Surface();

                                surfaceMaterials[surface] = tris.Material;

                                arcMesh.Surfaces[i] = surface;

                                surface.StartIndex = tris.StartIndex;
                                surface.PrimitiveCount = tris.Count;
                                surface.VertexOffset = 0;

                                int count = tris.StartIndex + (tris.Count * 3);
                                List<int> uniqueVertices = new List<int>();

                                int minIndex = int.MaxValue;
                                for (int j = tris.StartIndex; j < count; j++)
                                {
                                    int vidx = consolidatedMesh.Indices[j];
                                    if (!uniqueVertices.Contains(vidx))
                                    {
                                        uniqueVertices.Add(vidx);
                                    }
                                    if (vidx < minIndex)
                                    {
                                        minIndex = vidx;
                                    }
                                }
                                surface.MinVertexIndex = minIndex;
                                surface.NumVertices = uniqueVertices.Count;
                            }

                            VertexElement[] vertexElements = new VertexElement[]
                                {
                                    new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
                                    new VertexElement(12, VertexElementFormat.Vector3, VertexElementUsage.Normal, 0),
                                    new VertexElement(24, VertexElementFormat.Vector2, VertexElementUsage.TextureCoordinate, 0),
                                    new VertexElement(32, VertexElementFormat.Vector3, VertexElementUsage.Tangent, 0),
                                    new VertexElement(44, VertexElementFormat.Vector3, VertexElementUsage.Binormal, 0)
                                };

                            arcMesh.VertexDeclaration = new VertexDeclaration(vertexElements);

                        }

                    }



                    //Pina.Core.Source vertexSource;

                    //if (mesh.Sources.TryGetValue(mesh.Vertices.Input.SourceName, out vertexSource))
                    //{
                    //    // vertexSource ready
                    //    if (vertexSource.Values is FloatXYZValueCollection)
                    //    {
                    //        FloatXYZValueCollection xyzValues = (FloatXYZValueCollection)vertexSource.Values;
                    //        //xyzValues.XYZValues[0].X

                    //        // check for UV texture coords

                    //    }
                    //}
                }
            }

            arcModel.Meshes = arcMeshes.ToArray();


            // TODO: find better way to grab root scene...
            string rootSceneKey = new List<string>(pinaDoc.Libraries.VisualScenes.Keys)[0];
            Pina.Libraries.VisualScene scene = pinaDoc.Libraries.VisualScenes[rootSceneKey];

            arcModel.RootNode = new Node
                {
                    Children = new A3D.Node[scene.Nodes.Count],
                    Transformation = Matrix.Identity
                };

            for (int i = 0; i < scene.Nodes.Count; i++)
            {
                ParseNode(arcModel, pinaDoc, meshMap, surfaceMaterials, materials, scene.Nodes[i], (arcModel.RootNode.Children[i] = new Node()));
            }
            arcModel.Materials = materials.ToArray();

            //ParseNode(arcModel, pinaDoc, meshMap, scene.Nodes[0], (arcModel.RootNode = new Node()));
          //  scene.RootNode.Transformations
            if (callback != null)
            {
                callback(arcModel);
            }
        }

        static public void ParseNode(Model arcModel, Pina.Document pinaDoc, Dictionary<GeometryBase, Mesh> meshMap, Dictionary<Surface, string> surfaceMaterials, List<Material> materials, Pina.Libraries.Node colladaNode, A3D.Node meshNode)
        {
            meshNode.Name = colladaNode.Name;
            
            Matrix nodeTransform = Matrix.Identity;
            if (colladaNode.Transformations != null)
            {
                foreach (Pina.Libraries.VisualSceneTypes.Transformation transform in colladaNode.Transformations)
                {
                    if (transform is Pina.Libraries.VisualSceneTypes.Rotate)
                    {
                        Pina.Libraries.VisualSceneTypes.Rotate rotation = (Pina.Libraries.VisualSceneTypes.Rotate)transform;

                        Vector3 axis = new Vector3((float)rotation.Values[0], (float)rotation.Values[1], (float)rotation.Values[2]);
                        nodeTransform = Matrix.Multiply(Matrix.CreateFromAxisAngle(axis, MathHelper.ToRadians((float)rotation.Values[3])), nodeTransform);
                    }
                    else if (transform is Pina.Libraries.VisualSceneTypes.Translate)
                    {
                        Pina.Libraries.VisualSceneTypes.Translate translation = (Pina.Libraries.VisualSceneTypes.Translate)transform;
                        nodeTransform = Matrix.Multiply(Matrix.CreateTranslation((float)translation.Offset[0], (float)translation.Offset[1], (float)translation.Offset[2]), nodeTransform);
                    }
                    else if (transform is Pina.Libraries.VisualSceneTypes.Scale)
                    {
                        Pina.Libraries.VisualSceneTypes.Scale rotation = (Pina.Libraries.VisualSceneTypes.Scale)transform;
                        nodeTransform = Matrix.Multiply(Matrix.CreateScale((float)rotation.Factor[0], (float)rotation.Factor[1], (float)rotation.Factor[2]), nodeTransform);
                    }
                    else if (transform is Pina.Libraries.VisualSceneTypes.LookAt)
                    {
                        Pina.Libraries.VisualSceneTypes.LookAt lookat = (Pina.Libraries.VisualSceneTypes.LookAt)transform;
                        Vector3 cameraPosition = new Vector3((float)lookat.Position[0], (float)lookat.Position[1], (float)lookat.Position[2]);
                        Vector3 cameraTarget = new Vector3((float)lookat.InterestPosition[0], (float)lookat.InterestPosition[1], (float)lookat.InterestPosition[2]);
                        Vector3 cameraUp = new Vector3((float)lookat.UpVectorPosition[0], (float)lookat.UpVectorPosition[1], (float)lookat.UpVectorPosition[2]);
                        nodeTransform = Matrix.Multiply(Matrix.CreateLookAt(cameraPosition, cameraTarget, cameraUp), nodeTransform);
                    }
                    else if (transform is Pina.Libraries.VisualSceneTypes.Matrix)
                    {
                        Pina.Libraries.VisualSceneTypes.Matrix matrix = (Pina.Libraries.VisualSceneTypes.Matrix)transform;
                        //matrix.Values
                        Matrix m = new Matrix((float)matrix.Values[0], (float)matrix.Values[1], (float)matrix.Values[2], (float)matrix.Values[3],
                                    (float)matrix.Values[4], (float)matrix.Values[5], (float)matrix.Values[6], (float)matrix.Values[7],
                                    (float)matrix.Values[8], (float)matrix.Values[9], (float)matrix.Values[10], (float)matrix.Values[11],
                                    (float)matrix.Values[12], (float)matrix.Values[13], (float)matrix.Values[14], (float)matrix.Values[15]);
                        nodeTransform = Matrix.Multiply(Matrix.Transpose(m), nodeTransform);
                    }
                }
            }
            meshNode.Transformation = nodeTransform;

            List<A3D.Mesh> meshes = new List<Mesh>();

            if (colladaNode.Instances != null)
            {
                foreach (Pina.Instances.Instance instance in colladaNode.Instances)
                {
                    if (instance is Pina.Instances.GeometryInstance)
                    {
                        Pina.Instances.GeometryInstance geomInstance = (Pina.Instances.GeometryInstance)instance;
                        GeometryBase geom;
                        A3D.Mesh mesh;

                        //geomInstance.MaterialInstances[0].Symbol
                        //geomInstance.MaterialInstances[0].Target
                        
                        if (pinaDoc.Libraries.Geometries.TryGetValue(geomInstance.Url, out geom) && meshMap.TryGetValue(geom, out mesh))
                        {
                            meshes.Add(mesh);

                            foreach (Surface surface in mesh.Surfaces)
                            {
                                foreach(Pina.Instances.MaterialInstance matInstance in geomInstance.MaterialInstances)
                                {
                                    if(matInstance.Symbol == surfaceMaterials[surface])
                                    {
                                        bool found = false;
                                        for(int matIdx = 0; matIdx < materials.Count; matIdx++)
                                        {
                                            Material mat = materials[matIdx];

                                            if (mat.Name == matInstance.Target)
                                            {

                                                surface.MaterialIdx = matIdx;




                                                found = true;
                                                break;
                                            }
                                        }
                                        if (!found)
                                        {
                                            string fileUrl = null;
                                            string instanceEffectUrl;
                                            Pina.Libraries.EffectTypes.TextureParams.Surface foundSurface = null;

                                            instanceEffectUrl = pinaDoc.Libraries.Materials[matInstance.Target].Effect.Url;

                                            if (pinaDoc.Libraries.Effects[instanceEffectUrl].NewParams != null)
                                            {
                                                foreach (KeyValuePair<string, NewParam> pair in pinaDoc.Libraries.Effects[instanceEffectUrl].NewParams)
                                                {
                                                    if (pair.Value is Pina.Libraries.EffectTypes.TextureParams.Surface)
                                                    {
                                                        foundSurface = (Pina.Libraries.EffectTypes.TextureParams.Surface)pair.Value;
                                                        break;
                                                    }
                                                }

                                                if (foundSurface == null)
                                                {
                                                    throw new Exception("cannot parse texture");
                                                }

                                                Path filePath = new Path(pinaDoc.Libraries.Images[foundSurface.InitFrom].InitFrom);
                                                fileUrl = Path.Compose(arcModel.ColladaFilePath.ContainingDirectory, filePath).ToString();
                                            }

                                            surface.MaterialIdx = materials.Count;
                                            materials.Add(new Material { Name = matInstance.Target, DiffuseFilename = fileUrl });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            meshNode.Meshes = meshes.ToArray();

            if (colladaNode.Children != null)
            {
                meshNode.Children = new A3D.Node[colladaNode.Children.Count];

                for (int i = 0; i < colladaNode.Children.Count; i++)
                {
                    Pina.Libraries.Node childColladaNode = colladaNode.Children[i];
                    ParseNode(arcModel, pinaDoc, meshMap, surfaceMaterials, materials, childColladaNode, (meshNode.Children[i] = new Node()));
                }
            }
        }
    }
}

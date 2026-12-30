using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using A3D.Shaders;

namespace A3D
{
    public class Model
    {
        // TODO maybe this should be a URL
        public Path ColladaFilePath { get; private set; }

        public Material[] Materials;



        internal bool Initialized { get; private set; }

        internal Mesh[] Meshes;

        internal Dictionary<string, Node> Nodes;

        internal Node RootNode;

        public IShader Shader { get; set; }
        public static IShader DefaultShader { get; private set; }
        public static object sm_LockObject = new object();

        //public VertexShader VertexShader { get; private set; }
        //public PixelShader PixelShader { get; private set; }

        public Model(Uri colladaFilePath)
        {
            ColladaFilePath = new Path(colladaFilePath.ToString());
        }

        internal void BuildNodeMap()
        {
            Nodes = new Dictionary<string, Node>();
            BuildNodeMap(RootNode);
        }

        internal void BuildNodeMap(Node node)
        {
            if (node.Name != null)
            {
                try
                {
                    Nodes.Add(node.Name, node);
                }
                catch (Exception)
                {
                }
            }
            if (node.Children != null)
            {
                foreach (Node child in node.Children)
                {
                    child.Parent = node;
                    BuildNodeMap(child);
                }
            }
        }

        public Node GetNode(string name)
        {
            Node node;
            if (Nodes.TryGetValue(name, out node))
            {
                return node;
            }
            return null;
        }

        public Matrix GetTransform(Node node, Matrix transform)
        {
            List<Matrix> chain = new List<Matrix>();
            Node current = node;
            while (current != null)
            {
                chain.Insert(0, current.Transformation);
                current = current.Parent;
            }

            foreach (Matrix m in chain)
            {
                transform = Matrix.Multiply(m, transform);
            }

            return transform;
        }

        internal void Draw(GraphicsDevice device, ModelRenderingContext context)
        {
            if (!Shader.Bind(device))
            {
                return;
            }

            Shader.PrepareToDrawModel(device, context);

            DrawNode(RootNode, device, context);
        }

        internal void DrawNode(Node node, GraphicsDevice device, ModelRenderingContext context)
        {
            Matrix world = context.World;

            if (node.Transformation != null)
            {
                context.World = Matrix.Multiply(node.Transformation, context.World);
            }

            if (node.Meshes != null)
            {
                Shader.PrepareToDrawNode(device, context);

                foreach (Mesh mesh in node.Meshes)
                {
                    device.SetVertexBuffer(mesh.VertexBuffer);
                    device.Indices = mesh.IndexBuffer;

                    foreach (Surface surface in mesh.Surfaces)
                    {
                        Material mat = Materials[surface.MaterialIdx];
                        if (mat.Texture != null)
                        {
                            device.Textures[0] = mat.Texture;
                        }
                        device.DrawIndexedPrimitives(PrimitiveType.TriangleList, surface.VertexOffset, surface.MinVertexIndex, surface.NumVertices, surface.StartIndex, surface.PrimitiveCount);
                    }
                }
            }
            if (node.Children != null)
            {
                foreach (A3D.Node childNode in node.Children)
                {
                    DrawNode(childNode, device, context);
                }
            }

            // Reset world to parent's for siblings.
            context.World = world;
        }

        public void Initialize(GraphicsDevice device)
        {
            if (Initialized)
            {
                return;
            }

            foreach (Mesh mesh in Meshes)
            {
                // What's the case for this? We shouldn't get to intialize without a valid vertex declaration.
                if (mesh.VertexDeclaration.VertexStride == 0)
                {
                    continue;
                }
                mesh.VertexBuffer = new VertexBuffer(device, mesh.VertexDeclaration, /*part.NumVertices*/mesh.VertexData.Length * sizeof(float) / mesh.VertexDeclaration.VertexStride, BufferUsage.WriteOnly);
                mesh.VertexBuffer.SetData<float>(0, mesh.VertexData, 0, mesh.VertexData.Length, 0);

                #region 16 bit hack
                // Hack the indices to 16 bit
                short[] indices = new short[mesh.IndexData.Length];
                for (int i = 0; i < mesh.IndexData.Length; i++)
                {
                    indices[i] = (short)mesh.IndexData[i];
                }
                mesh.IndexElementSize = IndexElementSize.SixteenBits;
                #endregion

                //mesh.IndexBuffer = new IndexBuffer(device, mesh.IndexElementSize, mesh.IndexData.Length, BufferUsage.WriteOnly);
                mesh.IndexBuffer = new IndexBuffer(device, mesh.IndexElementSize, mesh.IndexData.Length, BufferUsage.WriteOnly);
                //mesh.IndexBuffer.SetData<int>(0, mesh.IndexData, 0, mesh.IndexData.Length);
                mesh.IndexBuffer.SetData<short>(0, indices, 0, mesh.IndexData.Length);
            }

            lock (sm_LockObject)
            {
                if (DefaultShader == null)
                {
                    DefaultShader = new DefaultModelShader();
                    DefaultShader.Initialize(device);
                }
            }

            Shader = DefaultShader;
            //PixelShader = PixelShader.FromStream(device, Application.GetResourceStream(new Uri(@"/HouseBuilder;component/Shaders/ModelPS.ps", UriKind.Relative)).Stream);
            //VertexShader = VertexShader.FromStream(device, Application.GetResourceStream(new Uri(@"/HouseBuilder;component/Shaders/ModelVS.vs", UriKind.Relative)).Stream);//device, @"/RenderTest;component/Shaders/ModelVS.vs");

            // Shouldn't we do this at load time instead of initialization?
            BuildNodeMap();

            Initialized = true;
        }

        public class IntersectionInfo
        {
            public Vector3 Point;
            public Vector3 Normal;

            public Node Node;
        }

        public IntersectionInfo Intersect(Ray ray, Matrix worldTransform)
        {
            return IntersectNode(RootNode, ray, worldTransform);
        }

        internal IntersectionInfo IntersectNode(Node node, Ray ray, Matrix worldTransform)
        {
            if (node.Transformation != null)
            {
                worldTransform = Matrix.Multiply(node.Transformation, worldTransform);
            }

            float closestDistance = float.MaxValue;
            IntersectionInfo bestIntersection = null;

            Matrix inverseWorld = Matrix.Invert(worldTransform);
            Ray localRay = ray;// new Ray(Vector3.Transform(ray.Position, inverseWorld), Vector3.TransformNormal(ray.Direction, inverseWorld));

            if (node.Meshes != null)
            {
                foreach (Mesh mesh in node.Meshes)
                {
                    int idx = 0;
                    while (idx < mesh.IndexData.Length)
                    {
                        int idx0 = mesh.IndexData[idx++] * 14;
                        int idx1 = mesh.IndexData[idx++] * 14;
                        int idx2 = mesh.IndexData[idx++] * 14;


                        Vector3 v0 = new Vector3(mesh.VertexData[idx0], mesh.VertexData[idx0 + 1], mesh.VertexData[idx0 + 2]);
                        Vector3 v1 = new Vector3(mesh.VertexData[idx1], mesh.VertexData[idx1 + 1], mesh.VertexData[idx1 + 2]);
                        Vector3 v2 = new Vector3(mesh.VertexData[idx2], mesh.VertexData[idx2 + 1], mesh.VertexData[idx2 + 2]);

                        v0 = Vector3.Transform(v0, worldTransform);
                        v1 = Vector3.Transform(v1, worldTransform);
                        v2 = Vector3.Transform(v2, worldTransform);

                        Vector3 intersection;
                        Vector3 normal;

                        if (Intersection.IntersectRayTriangle(localRay, v0, v1, v2, out intersection, out normal) == Intersection.RayTriangleIntersection.Intersect)
                        {
                            // intersection = Vector3.Transform(intersection, worldTransform);

                            float dist = (intersection - ray.Position).LengthSquared();
                            if (dist < closestDistance)
                            {
                                closestDistance = dist;
                                bestIntersection = new IntersectionInfo();
                                bestIntersection.Point = intersection;
                                bestIntersection.Normal = normal;
                                bestIntersection.Node = node;
                            }
                        }
                    }
                }
            }

            if (node.Children != null)
            {
                foreach (A3D.Node childNode in node.Children)
                {
                    IntersectionInfo intersection = IntersectNode(childNode, localRay, worldTransform);
                    if (intersection != null)
                    {
                        //intersection = Vector3.Transform((Vector3)intersection, worldTransform);
                        float dist = (intersection.Point - ray.Position).LengthSquared();
                        if (dist < closestDistance)
                        {
                            closestDistance = dist;
                            bestIntersection = intersection;
                        }
                    }
                }
            }

            return bestIntersection;
        }

    }
}

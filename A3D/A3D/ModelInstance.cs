using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Shapes;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using A3D.Shaders;

namespace A3D
{
    public class ModelInstance
    {
        public bool Initialized { get; private set; }

        //private Matrix m_InverseWorldTransform;
        //private Matrix m_InverseWorldTranspose;
        private Matrix m_WorldTransform;

        public Matrix WorldTransform
        {
            get
            {
                return m_WorldTransform;
            }
            set
            {
                m_WorldTransform = value;

                //m_InverseWorldTransform = Matrix.Invert(value);
                //m_InverseWorldTranspose = Matrix.Transpose(m_InverseWorldTransform);
            }
        }

        public Matrix GetWorldTransform(Node node)
        {
            if (Model == null)
            {
                return WorldTransform;
            }
            return Model.GetTransform(node, m_ScaleTransform*WorldTransform);
        }

        public Node GetNode(string name)
        {
            if (Model == null)
            {
                return null;
            }
            return Model.GetNode(name);
        }

        //public Matrix InverseWorldTransform
        //{
        //    get
        //    {
        //        return m_InverseWorldTransform;
        //    }
        //}

        //public Matrix InverseWorldTranspose
        //{
        //    get
        //    {
        //        return m_InverseWorldTranspose;
        //    }
        //}

        private Vector4 m_Tint;

        public Color ColorTint
        {
            get
            {
                return new Color(m_Tint.X, m_Tint.Y, m_Tint.Z, m_Tint.W);
            }
            set
            {
                m_Tint.X = value.R / 255.0f;
                m_Tint.Y = value.G / 255.0f;
                m_Tint.Z = value.B / 255.0f;
                m_Tint.W = value.A / 255.0f;
            }
        }

        public Vector4 Tint
        {
            get
            {
                return m_Tint;
            }
            set
            {
                m_Tint = value;
            }
        }

        public Model Model { get; private set; }
        public RasterizerState RasterizerState { get; set; }
        public DepthStencilState DepthStencilState { get; set; }
        //Model.VertexConstants m_VertexShaderConstants;
        //Model.PixelConstants m_PixelShaderConstants;

        public ModelInstance(Model model)
        {
            ColorTint = Color.White;

            //m_VertexShaderConstants = new Model.VertexConstants();
            //m_PixelShaderConstants = new Model.PixelConstants();

            WorldTransform = Matrix.CreateWorld(new Vector3(), Vector3.Forward, Vector3.Up);
            Model = model;
        }

        public void Initialize(GraphicsDevice device)
        {
            if (Initialized)
            {
                return;
            }
            if (!Model.Initialized)
            {
                Model.Initialize(device);
            }

            RasterizerState = new RasterizerState
            {
                CullMode = Microsoft.Xna.Framework.Graphics.CullMode.None
            };

            DepthStencilState = new DepthStencilState
            {
                DepthBufferEnable = true,
                DepthBufferWriteEnable = true,
                DepthBufferFunction = CompareFunction.LessEqual
            };

            Tint = new Vector4(1.0f);

            Initialized = true;
        }

        public void Draw(GraphicsDevice device, TimeSpan time, ICamera camera)
        {
            if (!Initialized)
            {
                return;
            }

            ModelRenderingContext context = new ModelRenderingContext
            {
                World = m_ScaleTransform * m_WorldTransform,
                Camera = camera,
                ModelInstance = this,
                TotalSeconds = (float)time.Minutes * 60.0f + (float)time.Seconds + (float)time.Milliseconds / 1000.0f
            };
            
            //IShader shader = Model.Shader;

            
            //m_VertexShaderConstants.WorldMatrix = world;
            //m_VertexShaderConstants.WorldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(world));
            //m_VertexShaderConstants.WorldViewProjectionMatrix = world * camera.ViewTransform * camera.ProjectionTransform;
            //m_VertexShaderConstants.ViewInverseMatrix = camera.InverseViewTransform;
            //m_VertexShaderConstants.TotalSeconds.X = (float)time.Minutes * 60.0f + (float)time.Seconds + (float)time.Milliseconds / 1000.0f;

            //device.SetVertexShaderConstantFloat4(0, ref m_VertexShaderConstants);

            //device.BlendState = BlendState.Opaque;
            //device.RasterizerState = RasterizerState;
            //device.DepthStencilState = DepthStencilState;

            Model.Draw(device, context);//, m_VertexShaderConstants, m_PixelShaderConstants);
        }

        public A3D.Model.IntersectionInfo Intersect(Ray ray)
        {
            return Model.Intersect(ray, WorldTransform);
        }

        private Vector3 m_Scale;
        private Matrix m_ScaleTransform = Matrix.Identity;

        public Vector3 Scale
        {
            get
            {
                return m_Scale;
            }
            set
            {
                m_ScaleTransform = Matrix.CreateScale((m_Scale = value));
            }
        }
    }
}

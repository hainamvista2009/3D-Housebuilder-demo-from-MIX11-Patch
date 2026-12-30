using Microsoft.Xna.Framework.Graphics;

namespace A3D.Shaders
{
    public class ModelShader<K, T> : IShader
        where T : struct
        where K : struct
    {
        public ModelVertexShader VertexShader { get; set; }
        public ModelPixelShader PixelShader { get; set; }

        public ModelShader()
        {
            m_HasValidVertexShaderConstants = !(VertexConstants is NullConstants);
            m_HasValidPixelShaderConstants = !(PixelConstants is NullConstants);
        }

        private bool m_HasValidVertexShaderConstants;
        protected K VertexConstants;

        private bool m_HasValidPixelShaderConstants;
        protected T PixelConstants;

        public virtual bool Bind(GraphicsDevice device)
        {
            if (VertexShader == null || PixelShader == null)
            {
                return false;
            }

            if (!VertexShader.Bind(device))
            {
                return false;
            }
            if (!PixelShader.Bind(device))
            {
                return false;
            }

            return true;
            //UpdateConstants(device);
        }

        public virtual void UpdateConstants(GraphicsDevice device)
        {
            if (m_HasValidVertexShaderConstants)
            {
                device.SetVertexShaderConstantFloat4<K>(0, ref VertexConstants);
            }

            if (m_HasValidPixelShaderConstants)
            {
                device.SetPixelShaderConstantFloat4(0, ref PixelConstants);
            }
        }


        public bool Initialize(GraphicsDevice device)
        {
            if (VertexShader == null || PixelShader == null)
            {
                return false;
            }

            VertexShader.Initialize(device);
            PixelShader.Initialize(device);
            return true;
        }


        public virtual void PrepareToDrawModel(GraphicsDevice device,  ModelRenderingContext context)
        {
        }

        public virtual void PrepareToDrawNode(GraphicsDevice device,  ModelRenderingContext context)
        {
        }
    }
}

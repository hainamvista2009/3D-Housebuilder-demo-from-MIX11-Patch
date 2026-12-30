using Microsoft.Xna.Framework.Graphics;

namespace A3D.Shaders
{
    public class ModelVertexShader : Asset, IGraphicsAsset
    {
        private VertexShader m_Shader;

        public bool Bind(GraphicsDevice device)
        {
            if (m_Shader != null)
            {
                device.SetVertexShader(m_Shader);
                return true;
            }
            return false;
        }

        public void Initialize(GraphicsDevice device)
        {
            m_Shader = VertexShader.FromStream(device, Stream);
            FreeAssetMemory();
        }
    }
}

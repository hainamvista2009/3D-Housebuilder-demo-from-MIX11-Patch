using Microsoft.Xna.Framework.Graphics;
namespace A3D.Shaders
{
    public class ModelPixelShader : Asset, IGraphicsAsset
    {
        private PixelShader m_Shader;

        public bool Bind(GraphicsDevice device)
        {
            if (m_Shader != null)
            {
                device.SetPixelShader(m_Shader);
                return true;
            }
            return false;
        }

        public void Initialize(GraphicsDevice device)
        {
            m_Shader = PixelShader.FromStream(device, Stream);
            FreeAssetMemory();
        }
    }
}

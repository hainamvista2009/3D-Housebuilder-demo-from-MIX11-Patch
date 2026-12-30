using Microsoft.Xna.Framework.Graphics;
using Pina.Libraries.VisualSceneTypes;
namespace A3D.Shaders
{
    public interface IShader
    {
        bool Bind(GraphicsDevice device);
        bool Initialize(GraphicsDevice device);

        void PrepareToDrawModel(GraphicsDevice device, ModelRenderingContext context);
        void PrepareToDrawNode(GraphicsDevice device, ModelRenderingContext context);
    }
}

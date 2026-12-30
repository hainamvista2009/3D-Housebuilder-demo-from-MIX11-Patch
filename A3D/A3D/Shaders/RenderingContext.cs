using Microsoft.Xna.Framework;

namespace A3D.Shaders
{
    public class ModelRenderingContext
    {
        public ModelInstance ModelInstance;
        public Matrix World;
        public ICamera Camera;
        public Node Node;
        public float TotalSeconds;
    }
}

using Microsoft.Xna.Framework;
using System;
using Microsoft.Xna.Framework.Graphics;

namespace A3D.Shaders
{
    internal struct VertexConstants
    {
        public Matrix WorldMatrix;
        public Matrix WorldInverseTransposeMatrix;
        public Matrix WorldViewProjectionMatrix;
        public Matrix ViewInverseMatrix;
        public Vector4 TotalSeconds;
    }

    internal struct PixelConstants
    {
        public Vector4 TintColor;
    }

    internal class DefaultModelShader : ModelShader<VertexConstants, PixelConstants>
    {
        public DefaultModelShader()
        {
            VertexShader = new ModelVertexShader();
            PixelShader = new ModelPixelShader();

            VertexShader.FromResource(new Uri(@"/A3D;component/Shaders/ModelVS.vs", UriKind.Relative));
            PixelShader.FromResource(new Uri(@"/A3D;component/Shaders/ModelPS.ps", UriKind.Relative));
        }

        public override void PrepareToDrawModel(Microsoft.Xna.Framework.Graphics.GraphicsDevice device, ModelRenderingContext context)
        {
            VertexConstants.WorldMatrix = context.World;
            VertexConstants.WorldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(context.World));
            VertexConstants.WorldViewProjectionMatrix = context.World * context.Camera.ViewTransform * context.Camera.ProjectionTransform;
            VertexConstants.ViewInverseMatrix = context.Camera.InverseViewTransform;
            VertexConstants.TotalSeconds.X = context.TotalSeconds;
            PixelConstants.TintColor = context.ModelInstance.Tint;

            //device.BlendState = BlendState.Opaque;
            device.RasterizerState = context.ModelInstance.RasterizerState;
            device.DepthStencilState = context.ModelInstance.DepthStencilState;

            //UpdateConstants(device);
            base.PrepareToDrawModel(device, context);
        }

        public override void PrepareToDrawNode(Microsoft.Xna.Framework.Graphics.GraphicsDevice device, ModelRenderingContext context)
        {
            VertexConstants.WorldMatrix = context.World;
            VertexConstants.WorldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(context.World));
            VertexConstants.WorldViewProjectionMatrix = context.World * context.Camera.ViewTransform * context.Camera.ProjectionTransform;
            //VertexConstants.ViewInverseMatrix = context.Camera.InverseViewTransform;

            UpdateConstants(device);

            base.PrepareToDrawNode(device, context);
        }
    }
}

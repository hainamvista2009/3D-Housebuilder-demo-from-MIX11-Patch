texture SkinTexture : register(t0);
sampler2D SkinSampler = sampler_state 
{
    Texture = <SkinTexture>;
    MipFilter = Linear;
    MinFilter = Anisotropic;
    MagFilter = Anisotropic;
    AddressU = Clamp;
    AddressV = Clamp;
};

struct VertexShaderOutput 
{
    float4 Position	     : POSITION;
    float2 UV		     : TEXCOORD0;
};

float4 main(VertexShaderOutput input) : COLOR 
{
	float4 skin = tex2D(SkinSampler, input.UV);

	return skin;
}
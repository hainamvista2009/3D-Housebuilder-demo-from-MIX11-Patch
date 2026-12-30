// transform object vertices to world-space
float4x4 WorldMatrix : register(c0);

// transform object normals, tangents, & binormals to world-space
float4x4 WorldInverseTransposeMatrix : register(c4);

// transform object vertices to view space and project them in perspective
float4x4 WorldViewProjectionMatrix : register(c8);

// provide tranform from "view" or "eye" coords back to world-space
float4x4 ViewInverseMatrix : register(c12);

// total seconds counter for animations
float TotalSeconds : register(c16);


//
// Vertex data from application
//
struct VertexData
{
  float3 Position	: POSITION0;
  float3 Normal	: NORMAL0;
  float2 UV		: TEXCOORD0;
  float3 Tangent	: TANGENT0;
  float3 Binormal	: BINORMAL0;
};

//
// Data passed from vertex shader to pixel shader
//
struct VertexShaderOutput
{
  float4 Position	     : POSITION;
  float2 UV		     : TEXCOORD0;
};

//
// Vertex shader with rotation
//
VertexShaderOutput main(VertexData input)
{
  VertexShaderOutput output;

  output.UV = input.UV.xy;

  float4 position = float4(input.Position.xyz, 1.0);	// object coordinates

  output.Position = mul(position, WorldViewProjectionMatrix);	// screen clipspace coords
    
  return output;
}

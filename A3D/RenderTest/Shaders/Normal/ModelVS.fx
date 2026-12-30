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
  float3 Position	: POSITION;
  float3 Normal	: NORMAL;
  float2 UV		: TEXCOORD0;
  float3 Tangent	: TANGENT;
  float3 Binormal	: BINORMAL;
};

//
// Data passed from vertex shader to pixel shader
//
struct VertexShaderOutput
{
  float4 Position	     : POSITION;
  float2 UV		     : TEXCOORD0;
  // The following values are passed in "World" coordinates since
  //   it tends to be the most flexible and easy for handling
  //   reflections, sky lighting, and other "global" effects.
  /*float3 LightVec	     : TEXCOORD1;
    float3 WorldNormal	 : TEXCOORD2;
    float3 WorldTangent	 : TEXCOORD3;
    float3 WorldBinormal : TEXCOORD4;
    float3 WorldView	 : TEXCOORD5;*/
	float3 TangentLight : TEXCOORD1;
	float3 TangentHalfVec : TEXCOORD2;
};

static const float3 LightPos = float3(-50.0f, -50.0f, 50.0f); // Lamp light direction

//
// Vertex shader with rotation
//
VertexShaderOutput main(VertexData input)
{
  VertexShaderOutput output;

  // Output texture coordinates and lighting
  output.UV = input.UV.xy* 5.0f;
  //float3 lv = normalize(-LightDir).xyz;

  // Normals are transformed with the inverse transpose instead of the
  // standard world matrix to eliminate scaling.
  float3 WorldNormal = mul(float4(input.Normal,0), WorldInverseTransposeMatrix).xyz;
  float3 WorldTangent = mul(float4(input.Tangent,0), WorldInverseTransposeMatrix).xyz;
  float3 WorldBinormal = mul(float4(input.Binormal,0), WorldInverseTransposeMatrix).xyz;

  // Get the vertex position
  float4 position = float4(input.Position.xyz, 1.0);	// object coordinates

  output.Position = mul(position, WorldViewProjectionMatrix);	// screen clipspace coords
  float3 worldPosition = mul(position, WorldMatrix).xyz;		// world coordinates
  //output.WorldView = normalize(ViewInverseMatrix[3].xyz - worldPosition);	// obj coords

    // Eye direction from vertex, for half vector
    // If eye position is at (0, 0, 0), -mvVertex points to eye position from vertex. Otherwise
    // direction to eye is: eyePosition - mvVertex
    float3 mvDirToEye = -worldPosition;
    float3 tbnDirToEye;
    tbnDirToEye.x = dot(mvDirToEye, WorldTangent);
    tbnDirToEye.y = dot(mvDirToEye, WorldBinormal);
    tbnDirToEye.z = dot(mvDirToEye, WorldNormal);
    
    // Light direction from vertex
    float3 mvDirToLight = LightPos - worldPosition; // For positional lights lights
    output.TangentLight.x = dot(mvDirToLight, WorldTangent);
    output.TangentLight.y = dot(mvDirToLight, WorldBinormal);
    output.TangentLight.z = dot(mvDirToLight, WorldNormal);
    
    // Half-vector for specular highlights
    output.TangentHalfVec = normalize(tbnDirToEye + output.TangentLight);
    
    
  return output;
}

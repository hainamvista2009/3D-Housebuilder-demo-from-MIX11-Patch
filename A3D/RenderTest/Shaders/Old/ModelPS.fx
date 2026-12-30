
texture NormalTexture : register(t0);
sampler2D NormalSampler = sampler_state {
    Texture = <NormalTexture>;
    MipFilter = Linear;
    MinFilter = Anisotropic;
    MagFilter = Anisotropic;
    AddressU = Clamp;
    AddressV = Clamp;
};

/* data passed from vertex shader to pixel shader */
struct VertexShaderOutput {
    float4 Position	     : POSITION;
    float2 UV		     : TEXCOORD0;
    // The following values are passed in "World" coordinates since
    // it tends to be the most flexible and easy for handling
    // reflections, sky lighting, and other "global" effects.
    /*float3 LightVec	     : TEXCOORD1;
    float3 WorldNormal	 : TEXCOORD2;
    float3 WorldTangent	 : TEXCOORD3;
    float3 WorldBinormal : TEXCOORD4;
    float3 WorldView	 : TEXCOORD5;*/
	float3 TangentLight : TEXCOORD1;
	float3 TangentHalfVec : TEXCOORD2;
};

static const float AmbientIntensity = 1.0f;
static const float3 AmbientColor = float3(0,0,0);
static const float3 LampColor = float3(1,1,1); //float3(1, 0.77, 0.47);
static const float3 SpecularColor = float3(1,1,1); //float3(1, 0.77, 0.47);
static const float LampDiffuseIntensity = 1.2f;
static const float SpecularIntensity = 1.0f;
static const float SpecularPower = 1000.0f;
static const float BumpFactor = 10.0f;

//
// Pixel Shader
//
float4 main(VertexShaderOutput input) : COLOR 
{
	// Normalize vertex normals
    //float3 Nn = normalize(input.WorldNormal);
    //float3 Tn = normalize(input.WorldTangent);
    //float3 Bn = normalize(input.WorldBinormal);

	//vec3 normal = normalize(texture2D(normalMap, gl_TexCoord[0].xy).xyz * 2.0 - 1.0);
	float3 normal = normalize(tex2D(NormalSampler, input.UV).rgb * 2.0 - 1.0);

	// Diffuse
    // Normalize interpolated direction to light
    float3 tbnNormDirToLight = normalize(input.TangentLight);
    // Full strength if normal points directly at light
    float diffuseIntensity = max(dot(tbnNormDirToLight, normal), 0.0);
    float3 diffuse = LampDiffuseIntensity * LampColor * diffuseIntensity;

    // Specular
    float3 specular = float3(0.0, 0.0, 0.0);
    // Only calculate specular light if light reaches the fragment.
    if (diffuseIntensity > 0.0) { 
        // Specular strength, Blinn–Phong shading model
        float specularModifier = max(dot(normal, normalize(input.TangentHalfVec)), 0.0); 
        specular = SpecularIntensity * SpecularColor * pow(specularModifier, SpecularPower);
    }

	// Final color calculation
	float3 result = clamp(AmbientColor + diffuse + specular, 0.0, 1.0);
	
	return float4(result.rgb, 1.0);
    //return float4(0.0, 0.0, 0.0, 1.0);
}
// Worn-out clothes: ragged hems, tears and dirt, worked out from where the cloth lies on the body. For SDToon and SDVinyl.
// TEXCOORD3 of the mesh, written by BodyShape.MarkCloth: xyz = place in the modelled pose (arms straight out), w = how far the nearest hem is.
// w above 5: only dirt (shoes); above 50: not cloth.
#ifndef SD_WORN_INCLUDED
#define SD_WORN_INCLUDED

float SDHash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
float SDNoise(float3 x)
{
    float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
    return lerp(lerp(lerp(SDHash(i), SDHash(i + float3(1,0,0)), f.x), lerp(SDHash(i + float3(0,1,0)), SDHash(i + float3(1,1,0)), f.x), f.y),
                lerp(lerp(SDHash(i + float3(0,0,1)), SDHash(i + float3(1,0,1)), f.x), lerp(SDHash(i + float3(0,1,1)), SDHash(i + float3(1,1,1)), f.x), f.y), f.z);
}
float SDTeeth(float x) { return 1 - abs(frac(x) * 2 - 1); }

// The same list is in BodyShape.cs, which leaves the skin behind these places. Chest and hips stay whole.
// Middle, half size (metres); side: 0 front, 1 back, 2 top of the arms; from which wear on; slant; 1 = threads hang across.
#define SD_TEARS 13
static const float4 SDTearAt[SD_TEARS] = {
    float4( 0.058, 0.235, 0.034, 0.022), float4(-0.064, 0.318, 0.028, 0.013), float4(-0.056, 0.165, 0.030, 0.016), float4( 0.066, 0.130, 0.020, 0.010),
    float4( 0.062, 0.500, 0.034, 0.016), float4(-0.105, 0.030, 0.030, 0.018), float4( 0.185, 0.030, 0.032, 0.015), float4(-0.215, 0.030, 0.026, 0.013),
    float4(-0.045, 0.565, 0.036, 0.014), float4( 0.060, 0.285, 0.030, 0.014), float4(-0.060, 0.200, 0.028, 0.015), float4( 0.040, 0.490, 0.026, 0.011),
    float4(-0.160, 0.600, 0.026, 0.012) };
static const float4 SDTearHow[SD_TEARS] = {
    float4(0, 0.10,  0.12, 1), float4(0, 0.35, -0.35, 1), float4(0, 0.25,  0.30, 0), float4(0, 0.60, -0.20, 0),
    float4(0, 0.30,  0.55, 0), float4(2, 0.15,  0.30, 0), float4(2, 0.40, -0.40, 0), float4(2, 0.55,  0.35, 0),
    float4(1, 0.20, -0.45, 0), float4(1, 0.30,  0.25, 1), float4(1, 0.45, -0.30, 0), float4(1, 0.60,  0.40, 0),
    float4(1, 0.50,  0.30, 0) };

/// Cuts holes with clip and returns the colour of what is left.
half3 SDWorn(float4 rest, half3 col, half worn)
{
    if (rest.w > 50 || worn <= 0) return col;
    float3 p = rest.xyz;
    float edge = 1;      // metres to the nearest torn edge
    if (rest.w < 5)
    {
        // Hems: strips of uneven length around arm, leg or waist.
        bool arm = abs(p.x) > 0.105 && p.y > 0.52;
        float round = arm ? atan2(p.y - 0.605, p.z - 0.03) : atan2(p.z - 0.035, abs(p.x) - 0.045);
        round = round * (arm ? 1.6 : 2.4) + (p.x > 0 ? 0 : 3.7);
        float k = floor(round), own = SDHash(float3(k, arm, 3)), small = SDHash(float3(floor(round * 3), 5, arm));
        float cut = (arm ? 0.030 : 0.044) * worn * (0.12 + 0.75 * own * SDTeeth(round) + 0.35 * small * SDTeeth(round * 3));
        edge = rest.w - cut;

        for (int i = 0; i < SD_TEARS; i++)
        {
            float4 at = SDTearAt[i], how = SDTearHow[i];
            float grown = saturate((worn - how.y) / 0.45);
            if (grown <= 0) continue;
            bool here = how.x < 0.5 ? p.z > 0.045 && !arm : how.x < 1.5 ? p.z < 0.045 : p.y > 0.602 && abs(p.x) > 0.06;
            if (!here) continue;
            float2 q = (how.x > 1.5 ? p.xz : p.xy) - at.xy;
            q.y -= q.x * how.z;
            float2 size = at.zw * (0.45 + 0.55 * grown);
            float across = q.x / size.x;
            float ragged = (SDTeeth(q.x * 95 + i * 0.37) - 0.5) * 0.34 + (SDTeeth(q.x * 41 + i * 0.71) - 0.5) * 0.30;
            float open = 1 - abs(across) - abs(q.y / size.y + ragged * (1 - abs(across)));      // above 0 = torn
            float d = -open * size.y;
            if (how.w > 0.5 && open > 0)
            {
                // A few threads still hold.
                float line_ = q.y / 0.0065 + sin(q.x * 70 + i) * 0.22;
                if (SDHash(float3(floor(line_), i, 1)) > 0.45 && abs(frac(line_) - 0.5) < 0.13) { edge = min(edge, 0.0005); continue; }
            }
            edge = min(edge, d);
        }
        clip(edge);
    }
    // Dirt in flat patches, more of it further down and towards the torn edges.
    float low = saturate(1 - p.y / 0.45);
    float dirt = SDNoise(p * 21) * 0.65 + SDNoise(p * 57 + 7) * 0.35 + low * 0.13;
    half patch_ = smoothstep(0.60, 0.615, dirt) * 0.5 + smoothstep(0.70, 0.715, dirt) * 0.5;
    half3 grey = dot(col, half3(0.3, 0.59, 0.11));
    half3 faded = lerp(col, grey * half3(1.0, 0.97, 0.88), 0.28 * worn) * (1 - 0.10 * worn);
    faded *= lerp(1, half3(0.62, 0.58, 0.48), patch_ * saturate(worn * 1.2));
    // Frayed border.
    half frayed = 1 - step(0.0022, edge);
    return lerp(faded, lerp(faded, faded * 0.35 + half3(0.42, 0.40, 0.35), 0.6), frayed);
}
#endif

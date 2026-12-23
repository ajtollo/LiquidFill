Shader "LiquidFill/LiquidFill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            sampler2D _MainTex;
            // a: level, tilt, churn, width/height.  b: surface colour.  c: bubbles, waves, rotation, pattern.
            half4 frag(V i) : SV_Target
            {
                float mask = tex2D(_MainTex, i.uv.xy).a, t = _FxTime, wide = i.a.w;
                float2 p = (i.uv.xy - 0.5) * float2(wide, 1); float sn, cs; sincos(i.c.z, sn, cs);
                float2 w = float2(p.x * cs - p.y * sn, p.x * sn + p.y * cs);                    // turned back, so "up" is always up on screen
                float ext = 0.5 * (abs(sn) * wide + abs(cs)), amp = (0.006 + 0.022 * i.a.z) * i.c.y;
                float level = lerp(-ext - 0.03, ext + 0.03, i.a.x) + w.x * i.a.y;
                float back = level + (sin(w.x * 17 - t * 3.1) + sin(w.x * 9 + t * 2.2)) * amp + 0.018, front = level + (sin(w.x * 14 + t * 4) + sin(w.x * 8.5 - t * 2.7)) * amp;
                float inB = Edge(back - w.y), inF = Edge(front - w.y), deep = front - w.y;
                half3 col = i.color.rgb * lerp(1.12, 0.55, saturate(deep * 1.1));
                if (i.c.w > 2.5) col *= 0.88 + 0.24 * Edge(sin((w.x + w.y) * 26 + t * 1.2) * 0.1);
                else if (i.c.w > 1.5) { float2 g = w * 16 + float2(t * 0.25, t * 0.1), gi = floor(g); float tw = pow(0.5 + 0.5 * sin(t * 3 + Hash(gi) * 40), 3); col = lerp(col, i.b.rgb, 0.55 * smoothstep(0.42, 0.75, Fbm(w * 3.2 + t * 0.08))); float2 gd = abs(frac(g) - 0.5); col += step(0.70, Hash(gi + 1)) * tw * saturate(0.10 - gd.x * gd.y * 60 - 0.12 * dot(gd, gd)) * 12; }
                else if (i.c.w > 0.5) { float vein = abs(Fbm(w * 5 + float2(0, -t * 0.12)) - 0.5); col = lerp(col * 0.32, lerp(i.color.rgb, i.b.rgb, 0.55) * 1.15, 1 - smoothstep(0.02, 0.10, vein)); }
                float2 q = float2(w.x * 9, w.y * 9 - t * 1.1), id = floor(q), off = float2(Hash(id), Hash(id + 9)) * 0.5 + 0.25; float r = 0.06 + 0.12 * Hash(id + 5), dist = length(frac(q) - off);
                float bub = step(1 - 0.65 * i.c.x, Hash(id + 3)) * inF * smoothstep(0.02, 0.10, deep);
                col = lerp(col, i.b.rgb, bub * (Edge(r - dist) * 0.25 + Edge(0.03 - abs(dist - r)) * 0.6));
                float foam = inF * Edge(0.014 + 0.03 * i.a.z * Noise(float2(w.x * 22, t * 3)) - deep); col = lerp(col, i.b.rgb, foam * i.b.a);
                half3 rim = lerp(i.color.rgb, i.b.rgb, 0.35); col = lerp(rim, col, inF);
                return Finish(col, mask * max(inF, inB), i);
            }
            ENDCG
        }
    }
}

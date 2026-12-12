// Diagnostic vision overlays: feeds traced on the floor, break glyphs, the lock ring.
// uv.x runs in metres along a feed, uv.y across it. _Mode 0 dashed (dead), 1 chevrons (live), 2 pulsing glyph.
Shader "Aurum/DiagnosticFlow" {
    Properties {
        _Color ("Color", Color) = (0.25,1,0.45,1)
        _Mode ("Mode", Float) = 0
        _Motion ("Motion", Float) = 1
        _Speed ("Speed m/s", Float) = 1.2
        _Fade ("Fade", Float) = 1
    }
    SubShader {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color; float _Mode,_Motion,_Speed,_Fade;
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            v2f vert(appdata_base v){ v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; return o; }
            fixed4 frag(v2f i):SV_Target {
                float across=abs(i.uv.y-.5)*2;
                float edge=1-smoothstep(.7,1,across);
                float a;
                if(_Mode<.5){
                    a=.55*step(frac(i.uv.x/.4),.5)*edge;
                }else if(_Mode<1.5){
                    // Chevrons pointing along +x (station to lock), moving with power.
                    float c=frac((i.uv.x-_Time.y*_Speed*_Motion)/.55-across*.35);
                    a=(.35+smoothstep(.0,.06,c)*smoothstep(.32,.24,c)*1.6)*edge;
                }else{
                    a=(.75+.25*sin(_Time.y*12.566)*_Motion)*edge;
                }
                return _Color*a*_Fade;
            }
            ENDCG
        }
    }
}

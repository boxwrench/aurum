// Diagnostic vision on screen: a green cast, fine scanlines and a darkened rim. The centre of the view
// (radius 0.25 of the short side) is left untouched so the player's focus stays clear.
Shader "Hidden/Aurum/DiagnosticScreen" {
    Properties { _MainTex ("", 2D) = "white" {} _Amount ("Amount", Float) = 0 }
    SubShader {
        ZTest Always Cull Off ZWrite Off
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_TexelSize; float _Amount;
            fixed4 frag(v2f_img i):SV_Target {
                fixed3 c=tex2D(_MainTex,i.uv).rgb;
                float2 d=(i.uv-.5)*float2(_MainTex_TexelSize.z*_MainTex_TexelSize.y,1); // width/height
                float r=length(d)*2;
                float w=smoothstep(.25,.85,r)*_Amount;
                float l=dot(c,float3(.3,.59,.11));
                fixed3 green=fixed3(.18,1,.4)*l*1.15;
                float lines=.9+.1*sin(i.uv.y*_MainTex_TexelSize.w*3.14159);
                fixed3 o=lerp(c,green*lines,w*.75);
                o*=1-.45*smoothstep(.7,1.25,r)*_Amount;
                return fixed4(o,1);
            }
            ENDCG
        }
    }
}

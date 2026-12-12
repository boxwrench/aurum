using UnityEngine;

// Pixel-sized glyphs avoid scaling the font atlas on fractional DPI displays.
static class Phosphor {
    static Font face;
    static GUIStyle style;
    static Texture2D raster;
    static readonly Color green=new Color(.48f,1,.61f);
    static readonly Color dim=new Color(.32f,.8f,.47f);
    public static float Scale=>Mathf.Min(Screen.width/860f,Screen.height/485f,1.8f);
    static void Fill(Rect r,Color color){
        GUI.color=color;
        GUI.DrawTexture(r,Texture2D.whiteTexture);
    }
    static void Panel(Rect box){
        Fill(box,new Color(.006f,.045f,.023f,.94f));
        if(!raster){
            raster=new Texture2D(1,3,TextureFormat.RGBA32,false);
            raster.filterMode=FilterMode.Point;
            raster.wrapMode=TextureWrapMode.Repeat;
            raster.SetPixels(new[]{new Color(0,0,0,.32f),Color.clear,Color.clear});
            raster.Apply();
        }
        GUI.color=Color.white;
        GUI.DrawTextureWithTexCoords(box,raster,new Rect(0,0,1,box.height/3));
        Fill(new Rect(box.x,box.y,2,box.height),dim);
        Fill(new Rect(box.x,box.y,box.width,1),new Color(.16f,.55f,.28f,.64f));
    }
    static void Print(float x,float y,string text,int size,Color color,bool cursor=false){
        if(!face)face=Resources.Load<Font>("DejaVuSansMono");
        if(style==null)style=new GUIStyle{alignment=TextAnchor.MiddleLeft};
        style.font=face;
        style.fontSize=size;
        style.normal.textColor=Color.white;
        Rect row=new Rect(Mathf.Round(x),Mathf.Round(y),Screen.width,size*1.5f);
        GUI.color=new Color(.05f,1,.27f,.2f);
        GUI.Label(new Rect(row.x-1,row.y,row.width,row.height),text,style);
        GUI.Label(new Rect(row.x+1,row.y,row.width,row.height),text,style);
        GUI.color=color;
        GUI.Label(row,text,style);
        if(cursor&&Time.unscaledTime%1.1f<.72f)
            Fill(new Rect(row.x+style.CalcSize(new GUIContent(text)).x+size*.4f,row.center.y-size*.46f,size*.5f,size),green);
    }
    static int Size(int units)=>Mathf.Max(9,Mathf.RoundToInt(units*Scale));
    public static void Status(string status,string command){
        Color saved=GUI.color;
        float u=Scale;
        Panel(new Rect(18*u,18*u,290*u,62*u));
        Print(30*u,24*u,status,Size(13),dim);
        Print(30*u,47*u,"> "+command,Size(14),green,true);
        GUI.color=saved;
    }
    public static void Message(string sender,string text,float age){
        Color saved=GUI.color;
        float u=Scale,x=(Screen.width-754*u)/2,y=Screen.height-130*u;
        Panel(new Rect(x,y,754*u,66*u));
        Print(x+14*u,y+6*u,sender,Size(13),dim);
        int count=Mathf.Clamp(Mathf.FloorToInt(age*55),0,text.Length);
        Print(x+14*u,y+29*u,"> "+text.Substring(0,count),Size(16),green,true);
        GUI.color=saved;
    }
    public static void Volume(string value){
        if(Event.current.type!=EventType.Repaint)return;
        Color saved=GUI.color;
        float u=Scale,x=Screen.width-204*u;
        Panel(new Rect(x,18*u,186*u,34*u));
        Print(x+12*u,24*u,"> AUDIO  "+value,Size(14),green);
        GUI.color=saved;
    }
    public static void Controls(bool held,bool captured){
        if(Event.current.type!=EventType.Repaint)return;
        Color saved=GUI.color;
        float u=Scale,y=Screen.height-49*u;
        Panel(new Rect(18*u,y,821*u,32*u));
        string controls=!captured?"> Cursor free   CLICK or TAB to resume mouse look":
            held?"> RELAY KEY   F connect at dais    E stow to walk    TAB cursor    ESC quit":
            "> WASD move  SHIFT run  TAB cursor  F use  E key  L look  -/+ vol  M mute  H hide  ESC quit";
        Print(30*u,y+5*u,controls,Size(14),dim);
        GUI.color=saved;
    }
}

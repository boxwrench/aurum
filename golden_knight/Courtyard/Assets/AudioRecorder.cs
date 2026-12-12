using System.IO;
using System.Threading;
using UnityEngine;

// Records what the listener hears, for automated level checks and for a person to review the route.
// Sits beside the AudioListener, so OnAudioFilterRead receives the final mix on the audio thread.
public sealed class AudioRecorder : MonoBehaviour {
    const int MaxSeconds=180;
    public int Callbacks;
    public float Peak;
    public double Seconds=>(double)Volatile.Read(ref written)/Mathf.Max(1,channels)/Mathf.Max(1,rate);
    float[] buffer;
    // Mean square of each whole second, for the "never silent" check.
    readonly double[] secondEnergy=new double[MaxSeconds];
    public float QuietestSecondDb(int skip){
        int whole=Volatile.Read(ref written)/Mathf.Max(1,channels)/Mathf.Max(1,rate);
        double low=double.MaxValue;
        for(int i=skip;i<whole;i++)low=System.Math.Min(low,secondEnergy[i]);
        return whole>skip?10*Mathf.Log10((float)low+1e-18f):-180;
    }
    int written,channels=2,rate;
    void Awake(){
        rate=AudioSettings.outputSampleRate;
        buffer=new float[MaxSeconds*Mathf.Max(rate,1)*2];
    }
    void OnAudioFilterRead(float[] data,int count){
        channels=count;
        int at=written,n=Mathf.Min(data.Length,buffer.Length-at);
        float peak=Peak;
        int frame=rate*count;
        for(int i=0;i<n;i++){
            buffer[at+i]=data[i];float a=Mathf.Abs(data[i]);if(a>peak)peak=a;
            int second=(at+i)/frame;
            if(second<MaxSeconds)secondEnergy[second]+=data[i]*data[i]/frame;
        }
        Peak=peak;
        Volatile.Write(ref written,at+n);
        Interlocked.Increment(ref Callbacks);
    }
    // 16-bit PCM WAV of everything heard so far.
    public bool Write(string path){
        int n=Volatile.Read(ref written);
        if(n==0||rate==0)return false;
        using(var w=new BinaryWriter(File.Create(path))){
            w.Write("RIFF".ToCharArray());w.Write(36+n*2);w.Write("WAVE".ToCharArray());
            w.Write("fmt ".ToCharArray());w.Write(16);w.Write((short)1);w.Write((short)channels);
            w.Write(rate);w.Write(rate*channels*2);w.Write((short)(channels*2));w.Write((short)16);
            w.Write("data".ToCharArray());w.Write(n*2);
            for(int i=0;i<n;i++)w.Write((short)Mathf.Clamp(Mathf.RoundToInt(buffer[i]*32767),-32768,32767));
        }
        return true;
    }
}

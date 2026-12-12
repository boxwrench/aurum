using UnityEditor;
using UnityEngine;

// Import rules for the generated clips in Resources/Audio (made by audio/prep.py).
// Beds stream. Everything played on cue loads up front so PlayScheduled lands on the relay beat.
public class AudioImport : AssetPostprocessor {
    static readonly string[] Beds = {"/rain_open.", "/rain_sheltered.", "/keep.", "/steam.", "/lamp.", "/terminal."};
    static readonly string[] Spatial = {"/foot/", "/armour/", "/draw/", "/pipes/", "/steam.", "/lamp.", "/relay_", "/terminal.", "/reactor."};
    void OnPreprocessAudio(){
        if(!assetPath.Contains("/Resources/Audio/"))return;
        var importer=(AudioImporter)assetImporter;
        bool bed=System.Array.Exists(Beds,b=>assetPath.Contains(b));
        importer.forceToMono=System.Array.Exists(Spatial,s=>assetPath.Contains(s));
        importer.loadInBackground=bed;
        var settings=importer.defaultSampleSettings;
        settings.loadType=bed?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
        settings.preloadAudioData=!bed;
        settings.compressionFormat=assetPath.EndsWith(".wav")?AudioCompressionFormat.PCM:AudioCompressionFormat.Vorbis;
        settings.quality=.7f;
        importer.defaultSampleSettings=settings;
    }
}

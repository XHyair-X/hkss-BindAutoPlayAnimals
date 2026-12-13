using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.IO;
using System.Collections;
using GlobalSettings;
using System.Reflection;
using UnityEngine.Networking;

namespace SilkSongAnimalsPlugin;

[BepInAutoPlugin(id: "io.github.xhyair.silksonganimalsplugin")]
public partial class SilkSongAnimalsPluginPlugin : BaseUnityPlugin
{
    public static SilkSongAnimalsPluginPlugin Instance { get; private set; }
    public static BepInEx.Logging.ManualLogSource Log { get; private set; }
    public static AudioSource MyAudioSource;

    private void Awake()
    {
        Instance = this;
        Log = Logger;

        GameObject audioObj = new GameObject("AnimalsAudioPlayer");
        DontDestroyOnLoad(audioObj);
        MyAudioSource = audioObj.AddComponent<AudioSource>();
        MyAudioSource.loop = false;
        MyAudioSource.playOnAwake = false;

        LoadAudioFromEmbeddedResource();

        var harmony = new Harmony("io.github.xhyair.silksonganimalsplugin");
        harmony.PatchAll();
        
        Log.LogInfo("plugin loaded successfully.");
    }

    private void LoadAudioFromEmbeddedResource()
    {
        var assembly = Assembly.GetExecutingAssembly();
        string resourceName = "SilkSongAnimalsPlugin.animals.wav"; 
        
        Stream stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            Log.LogError($"找不到内嵌资源: {resourceName}");
            return;
        }

        byte[] audioBytes;
        using (MemoryStream ms = new MemoryStream())
        {
            stream.CopyTo(ms);
            audioBytes = ms.ToArray();
        }

        string tempWavPath = Path.Combine(Application.persistentDataPath, "animals_temp.wav");
        File.WriteAllBytes(tempWavPath, audioBytes);

        StartCoroutine(LoadAudioFromTempFile(tempWavPath));
    }

    private IEnumerator LoadAudioFromTempFile(string path)
    {
        string uri = "file:///" + path.Replace("\\", "/");
        using (var www = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.WAV))
        {
            yield return www.SendWebRequest();
            
            if (www.result == UnityWebRequest.Result.Success)
            {
                MyAudioSource.clip = DownloadHandlerAudioClip.GetContent(www);
                Log.LogInfo("loaded embedded audio successfully.");
            }
            else
            {
                Log.LogError($"loaded embedded audio failed: {www.error}");
            }
        }

        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}

public static class MusicManager
{
    public static int BindCount = 0;

    public static void ResetPitch()
    {
        BindCount = 0;
        if (SilkSongAnimalsPluginPlugin.MyAudioSource != null)
        {
            SilkSongAnimalsPluginPlugin.MyAudioSource.Stop();
            SilkSongAnimalsPluginPlugin.MyAudioSource.pitch = 1.0f;
        }
    }

    public static void StopMusic()
    {
        if (SilkSongAnimalsPluginPlugin.MyAudioSource != null)
        {
            SilkSongAnimalsPluginPlugin.MyAudioSource.Stop();
        }
    }

     public static void UnPauseMusic()
    {
        if (SilkSongAnimalsPluginPlugin.MyAudioSource != null)
        {
            SilkSongAnimalsPluginPlugin.MyAudioSource.UnPause();
        }
    }

    public static void PauseMusic()
    {
        if (SilkSongAnimalsPluginPlugin.MyAudioSource != null)
        {
            SilkSongAnimalsPluginPlugin.MyAudioSource.Pause();
        }
    }
}

[HarmonyPatch(typeof(HeroController), "BindCompleted")]
public class BindPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (Gameplay.WarriorCrest.IsEquipped)
        {
            if (SilkSongAnimalsPluginPlugin.MyAudioSource != null && SilkSongAnimalsPluginPlugin.MyAudioSource.clip != null)
            {
                float targetPitch = 1.0f + (MusicManager.BindCount * 0.1f);
                
                MusicManager.BindCount++;

                if (targetPitch > 2.5f) targetPitch = 2.5f;

                SilkSongAnimalsPluginPlugin.MyAudioSource.pitch = targetPitch;

                SilkSongAnimalsPluginPlugin.MyAudioSource.Play();

                SilkSongAnimalsPluginPlugin.Log.LogInfo($"music played. Speed: {targetPitch:F1}x Times: {MusicManager.BindCount}");
            }
        }
    }
}

[HarmonyPatch(typeof(HeroController), "PauseAudio")]
public class PauseAudioPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        MusicManager.PauseMusic();
        SilkSongAnimalsPluginPlugin.Log.LogInfo("Music paused");
    }
}

[HarmonyPatch(typeof(HeroController), "UnPauseAudio")]
public class UnPauseAudioPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        MusicManager.UnPauseMusic();
        SilkSongAnimalsPluginPlugin.Log.LogInfo("Music unpaused");
    }
}

[HarmonyPatch(typeof(HeroController), "Die")]
public class DiePatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        MusicManager.ResetPitch();
        SilkSongAnimalsPluginPlugin.Log.LogInfo("Music resetted");
    }
}

[HarmonyPatch(typeof(HeroController), "DieFromHazard")]
public class DieFromHazardPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        MusicManager.ResetPitch();
        SilkSongAnimalsPluginPlugin.Log.LogInfo("Music resetted");
    }
}

[HarmonyPatch(typeof(HeroController), "MaxHealth")]
public class MaxHealthPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        MusicManager.ResetPitch();
        SilkSongAnimalsPluginPlugin.Log.LogInfo("Music resetted");
    }
}
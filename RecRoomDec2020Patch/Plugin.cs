using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

// change this to whatever you want your 2020 patch to be
[BepInPlugin("com.randomserver.dec2020", "RR Dec 2020", "1.0.0")]
public class Plugin : BasePlugin
{
    public static new ManualLogSource Log;
    public override void Load()
    {
        Log = base.Log;
        new Harmony("com.randomserver.dec2020").PatchAll();
        Log.LogInfo("Patch Loaded");
    }
}

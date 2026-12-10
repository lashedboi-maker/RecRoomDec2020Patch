using RecRoom.AntiCheat;
using HarmonyLib;
using System.Text;
using Il2CppSystems;
using BepInEx;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CodeStage.AntiCheat.Detectors;


namespace RecRoomDec2020Patch.Patches;

// this is for EACManager, im no coder so... if it works, it works:)
public static class Manager
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(EACManager), "Start")]
    public static bool Prefix()
    {
        return false;
    }
    [HarmonyPatch(typeof(EACManager), "OnApplicationQuit")]
    public static class EACManagerQuitPatch
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            return false;
        }
    }
    [HarmonyPatch(typeof(EACManager), "Update")]
    public static class EACManagerUpdatePatch
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            return false;
        }
    }
    [HarmonyPatch(typeof(EACManager), "GenerateChallengeResponse")]
    public static class EACChallengePatch
    {
        [HarmonyPrefix]
        public static bool Prefix(ref string __result)
        {
            __result = "dGVzdA==";
            return false;
        }
    }
    // this is cheatmanager, i was thinking of putting it in a different .cs file but i was lazy.
    [HarmonyPatch(typeof(CheatManager), "Awake")]
    public static class BanCheatManagerNOW
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            Plugin.Log.LogInfo("CheatManager is le disabled");
            return false;
        }
    }
    // same as HileManager lol
    [HarmonyPatch(typeof(HileManager), "Awake")]
    public static class BanHileManagerNOW
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            Plugin.Log.LogInfo("HileManager is le disabled");
            return false;
        }
    }
    [HarmonyPatch(typeof(HileManager), "OnInjectionDetected")]
    public static class BanHileReport
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            Plugin.Log.LogInfo("HileManager injection report blocked");
            return false;
        }
    }
    [HarmonyPatch(typeof(HileManager), "OnApplicationFocus")]
    public static class BanHileFocus
    {
        [HarmonyPrefix]
        public static bool Prefix()
        {
            return false;
        }
    }
    [HarmonyPatch]
    public static class BanInjectionDetector
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            return AccessTools.GetDeclaredMethods(typeof(InjectionDetector))
                .Where(m => m.Name == "StartDetection")
                .Cast<MethodBase>();
        }

        [HarmonyPrefix]
        public static bool Prefix()
        {
            Plugin.Log.LogInfo("InjectionDetector is le disabled");
            return false;
        }
    }
}

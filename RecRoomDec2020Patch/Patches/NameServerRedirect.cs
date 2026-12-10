using BestHTTP;
using HarmonyLib;

namespace RecRoomDec2020Patch.Patches;

public static class Redirect
{
    public const string RecRoomNameServerURL = "ns.rec.net";
    public const string YourNameServerURL = "http://localhost:2059"; // add your own server url to this.
    public static bool LogAllRequests = false;
}

[HarmonyPatch(typeof(HTTPRequest), "Send")]
public static class BestHttpRedirect
{
    [HarmonyPrefix]
    public static void Prefix(HTTPRequest __instance)
    {
        var uri = __instance.Uri;
        string original = uri.AbsoluteUri;

        if (uri.Host == Redirect.RecRoomNameServerURL)
        {
            string redirected = Redirect.YourNameServerURL + uri.PathAndQuery;
            __instance.Uri = new Il2CppSystem.Uri(redirected);
            Plugin.Log.LogInfo($"Redirected: {original} -> {redirected}");
            return;
        }

        bool local = uri.Host == "localhost";
        if (Redirect.LogAllRequests || !local)
            Plugin.Log.LogInfo($"Request: {original}");
    }
}
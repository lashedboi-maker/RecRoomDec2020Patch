using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;

namespace RecRoomDec2020Patch.Patches;

public static class PhotonConfig
{
    public const bool Enabled = true;
    public const string AppIdRealtime = "PLEASE CHANGE THIS";
    public const string AppIdVoice = "PLEASE CHANGE THIS";
    public static readonly string AppVersion = "";
    public static readonly string Server = "";
    public static readonly int Port = 0;
    public const bool UseNameServer = true;
    public static readonly string FixedRegion = "";

    public static void Apply(AppSettings s)
    {
        if (!Enabled || s == null)
            return;

        s.AppIdRealtime = AppIdRealtime;
        s.AppIdVoice = AppIdVoice;
        if (AppVersion != "")
            s.AppVersion = AppVersion;
        if (Server != "")
            s.Server = Server;
        if (Port != 0)
            s.Port = Port;
        s.UseNameServer = UseNameServer;
        if (FixedRegion != "")
            s.FixedRegion = FixedRegion;

        Plugin.Log.LogInfo($"Photon applied: version={s.AppVersion} server={s.Server} port={s.Port} nameServer={s.UseNameServer} region={s.FixedRegion}");
    }
}

[HarmonyPatch]
public static class PhotonConnectPatch
{
    static IEnumerable<MethodBase> TargetMethods()
    {
        return AccessTools.GetDeclaredMethods(typeof(PhotonNetwork))
            .Where(m => m.Name == "ConnectUsingSettings")
            .Cast<MethodBase>();
    }

    [HarmonyPrefix]
    public static void Prefix(object[] __args)
    {
        var settings = PhotonNetwork.PhotonServerSettings;
        if (settings != null)
            PhotonConfig.Apply(settings.AppSettings);

        foreach (var arg in __args)
        {
            if (arg is AppSettings passed)
                PhotonConfig.Apply(passed);
        }
    }
}
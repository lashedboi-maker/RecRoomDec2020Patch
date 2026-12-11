using HarmonyLib;

namespace RecRoomDec2020Patch.Patches;

public static class Images
{
    private const string KeyId = "revival";
    private const string FakeHeader = "key-id=KEY:RSA:revival.rec.net;data=AAAA";

    [HarmonyPatch(typeof(OHDHPENHDAP), "JCHKODEDLIL")]
    public static class KeyIdPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(ref string __result)
        {
            __result = KeyId;
            return false;
        }
    }

    [HarmonyPatch(typeof(OHDHPENHDAP), "DHEFMCDHLCG")]
    public static class VerifyPatch
    {
        private static bool _logged;

        [HarmonyPrefix]
        public static bool Prefix(ref bool __result)
        {
            if (!_logged)
            {
                _logged = true;
                Plugin.Log.LogInfo("Image signature verification is disabled");
            }

            __result = true;
            return false;
        }
    }

    [HarmonyPatch(typeof(HOOILIHKMEG), "NCEALEFPEKL")]
    public static class GetHeaderPatch
    {
        [HarmonyPostfix]
        public static void Postfix(string __0, ref string __result)
        {
            if (string.Equals(__0, "Content-Signature", System.StringComparison.OrdinalIgnoreCase))
                __result = FakeHeader;
        }
    }

    [HarmonyPatch(typeof(HOOILIHKMEG), "BJGFJOOAJLN")]
    public static class HasHeaderPatch
    {
        [HarmonyPostfix]
        public static void Postfix(string __0, ref bool __result)
        {
            if (string.Equals(__0, "Content-Signature", System.StringComparison.OrdinalIgnoreCase))
                __result = true;
        }
    }
}

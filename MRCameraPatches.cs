using HarmonyLib;
using UnityEngine;

namespace BSPWS;
internal class MRCameraPatches
{
    [HarmonyPatch("CP_SDK_BS.UI.DefaultComponentsOverrides.BS_CFloatingPanel", "Init")]
    [HarmonyPostfix]
    static void SetChatPanelLayer(MonoBehaviour __instance)
    {
        System.Console.WriteLine(__instance.gameObject.name);
        if (__instance.gameObject.name == "ChatFloatingPanel")
        {
            __instance.gameObject.layer = LayerMask.NameToLayer("DontShowInExternalMRCamera");
        }
    }
}
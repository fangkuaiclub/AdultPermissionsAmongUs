using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace AdultPermissions;

[BepInPlugin(Id, ModName, VersionString)]
[BepInProcess("Among Us.exe")]
public partial class AdultPermissions : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);
    public const string ModName = "Adult Permissions";
    public const string Id = "farewell.fangkuai.ap";
    public const string VersionString = "1.0.0";

    public override void Load()
    {
        Harmony.PatchAll(typeof(MainMenuManagerPatch));
    }
    public class MainMenuManagerPatch
    {
        [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.LateUpdate))]
        public static void Prefix(MainMenuManager __instance)
        {
            GameObject.Find("AccountManager/UpdateGuardianEmail")?.SetActive(false);
        }
    }
}
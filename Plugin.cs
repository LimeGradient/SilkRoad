using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SilkRoad.Patches;
using SilkRoad.UI;

namespace SilkRoad
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        Menu menu = new Menu();

        public static new ManualLogSource Logger;

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

            harmony.PatchAll();

            menu.CreateMenu();
        }
    }
}
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SilkRoad.Patches;
using SilkRoad.UI;
using UnityEngine.SceneManagement;

namespace SilkRoad
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        Menu menu = new Menu();
        bool hasCreatedMenu = false;

        public static new ManualLogSource Logger;

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;
            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

            harmony.PatchAll();

            
        }

        private void Update()
        {
            if (SceneManager.GetActiveScene().name.Equals("Menu_Title") && !hasCreatedMenu)
            {
                menu.CreateMenu();
                hasCreatedMenu = true;
                return;
            }
        }
    }
}
using BepInEx;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using UniverseLib;
using UniverseLib.Input;
using UniverseLib.UI;

namespace SilkRoad.UI
{
    class Menu
    {
        public static UIBase uiBase { get; private set; }
        public static bool ShowMenu = false;

        private SRPanel panel;

        public void CreateMenu()
        {
            Universe.Init(1f, LateInit, Log, new()
            {
                Disable_EventSystem_Override = false,
                Force_Unlock_Mouse = true,
                Unhollowed_Modules_Folder = Paths.BepInExRootPath
            });
            
        }

        private void LateInit()
        {
            uiBase = UniversalUI.RegisterUI(MyPluginInfo.PLUGIN_GUID, UiUpdate);
            panel = new(uiBase);

            panel.SetActive(false);
        }

        void UiUpdate()
        {
            if (InputManager.GetKeyDown(KeyCode.Tab))
            {
                panel.SetActive(!panel.Enabled);
            }
        }

        #region LOGGING

        public static void Log(object message)
            => Log(message, LogType.Log);

        public static void LogWarning(object message)
            => Log(message, LogType.Warning);

        public static void LogError(object message)
            => Log(message, LogType.Error);

        public static void LogUnity(object message, LogType logType)
        {
            Log($"[Unity] {message}", logType);
        }

        private static void Log(object message, LogType logType)
        {
            string log = message?.ToString() ?? "";

            switch (logType)
            {
                case LogType.Assert:
                case LogType.Log:
                    Debug.Log(log);
                    break;

                case LogType.Warning:
                    Debug.LogWarning(log);
                    break;

                case LogType.Error:
                case LogType.Exception:
                    Debug.LogError(log);
                    break;
            }
        }

        #endregion
    }
}

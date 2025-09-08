using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SilkRoad.Patches
{
    class StartManagerPatch
    {
        [HarmonyPatch(typeof(UIManager), nameof(UIManager.GoToMainMenu))]
        [HarmonyPostfix]
        static void Postfix()
        {
            Debug.Log("hi there menu");
        }
    }
}

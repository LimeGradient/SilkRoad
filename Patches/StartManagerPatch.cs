using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SilkRoad.Patches
{
    class StartManagerPatch
    {
        [HarmonyPatch(typeof(StartManager), "Start")]
        [HarmonyPostfix]
        static void StartPostfix(StartManager __instance, IEnumerator __result, ref AsyncOperation ___loadop)
        {
            if (Managers.ConfigManager.Instance.config.MISC_SKIPINTRO.value)
            {
                __instance.gameObject.GetComponent<Animator>().speed = 99999;
            }
        }
    }
}

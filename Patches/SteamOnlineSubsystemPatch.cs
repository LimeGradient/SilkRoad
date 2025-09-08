using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SilkRoad.Patches
{
    [HarmonyPatch]
    class SteamOnlineSubsystemPatch
    {
        [HarmonyPatch(typeof(SteamOnlineSubsystem), nameof(SteamOnlineSubsystem.PushAchievementUnlock))]
        [HarmonyPrefix]
        static void PushAchievementUnlockPrefix(ref bool __runOriginal, string achievementId)
        {
            Debug.Log("[SilkRoad]: Blocked " + achievementId + " from being unlocked.");
            __runOriginal = false;
        }
    }
}
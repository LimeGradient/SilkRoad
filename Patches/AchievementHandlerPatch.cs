using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SilkRoad.Patches
{
    [HarmonyPatch]
    class AchievementHandlerPatch
    {
        [HarmonyPatch(typeof(AchievementHandler), "Start")]
        [HarmonyPostfix]
        public static void StartPostfix(AchievementHandler __instance)
        {
            GameManager gm = Traverse.Create(__instance).Field("gm").GetValue<GameManager>();
            gm.AwardAchievement("FIRST_CREST");
        }
    }
}
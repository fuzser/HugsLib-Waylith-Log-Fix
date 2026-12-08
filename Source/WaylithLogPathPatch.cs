using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace WorldLeader.HugsLibWaylithLogFix;

[StaticConstructorOnStartup]
public static class WaylithLogPathPatch
{
    private const string HarmonyId = "worldleader.hugslib.waylithlogfix";
    private const string LegacyAssemblyName = "HugsLib.1.7.Fix";

    static WaylithLogPathPatch()
    {
        if (IsLegacyReplacementFixLoaded())
        {
            Log.Warning("[HugsLib Waylith Log Fix] The legacy full HugsLib replacement is active. " +
                "This add-on patch will not install itself. Disable the legacy replacement and enable the original HugsLib instead.");
            return;
        }

        Type utilityType = AccessTools.TypeByName("HugsLib.Utils.HugsLibUtility");
        MethodInfo target = utilityType == null
            ? null
            : AccessTools.Method(utilityType, "TryGetLogFilePath");

        if (target == null)
        {
            Log.Error("[HugsLib Waylith Log Fix] HugsLibUtility.TryGetLogFilePath was not found. " +
                "Make sure the original HugsLib is enabled and loaded before this patch.");
            return;
        }

        MethodInfo postfix = AccessTools.Method(typeof(WaylithLogPathPatch), nameof(UseWaylithLogDirectory));
        new Harmony(HarmonyId).Patch(target, postfix: new HarmonyMethod(postfix));
    }

    private static bool IsLegacyReplacementFixLoaded()
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (string.Equals(assembly.GetName().Name, LegacyAssemblyName, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static void UseWaylithLogDirectory(ref string __result)
    {
        if (!string.IsNullOrEmpty(__result) && File.Exists(__result))
        {
            return;
        }

        string persistentDataPath = Application.persistentDataPath;
        if (string.IsNullOrEmpty(persistentDataPath))
        {
            return;
        }

        string waylithLog = Path.Combine(persistentDataPath, "Logs", "Player.log");
        if (File.Exists(waylithLog))
        {
            __result = waylithLog;
        }
    }
}

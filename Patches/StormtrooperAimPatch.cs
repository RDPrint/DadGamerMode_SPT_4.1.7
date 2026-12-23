using System;
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

namespace RDPrint.DadGamerMode.Patches
{
    internal class StormtrooperAimPatch : ModulePatch
    {
        private static readonly FieldInfo OffsetStandardField =
            AccessTools.Field(typeof(BotAimingData), "_offsetStandart");

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotAimingData), "RecalcOffset");
        }

        [PatchPostfix]
        private static void Postfix(BotAimingData __instance)
        {
            try
            {
                if (__instance == null || OffsetStandardField == null || !dadGamerPlugin.StormtrooperAimEnabled.Value)
                {
                    return;
                }

                float spreadMultiplier = GetSpreadMultiplier(dadGamerPlugin.StormtrooperAimAccuracy.Value);
                if (spreadMultiplier <= 1.0001f)
                {
                    return;
                }

                Vector3 offset = (Vector3)OffsetStandardField.GetValue(__instance);
                float dist = __instance.LastDist2Target;

                if (offset.sqrMagnitude > 0.0001f)
                {
                    offset *= spreadMultiplier;
                }
                else if (dist > 0.01f)
                {
                    // Vanilla skips aim offset inside DIST_TO_SHOOT_NO_OFFSET; inject close-range scatter so bosses/AI don't laser at CQB.
                    float closeRadius = dist * 0.06f * (spreadMultiplier - 1f);
                    offset = new Vector3(
                        UnityEngine.Random.Range(-closeRadius, closeRadius),
                        UnityEngine.Random.Range(-closeRadius * 0.5f, closeRadius * 0.5f),
                        UnityEngine.Random.Range(-closeRadius, closeRadius));
                }

                OffsetStandardField.SetValue(__instance, offset);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }

        private static float GetSpreadMultiplier(string accuracyPreset)
        {
            if (string.Equals(accuracyPreset, "25%", StringComparison.OrdinalIgnoreCase))
            {
                return 6.0f;
            }

            if (string.Equals(accuracyPreset, "50%", StringComparison.OrdinalIgnoreCase))
            {
                return 3.5f;
            }

            if (string.Equals(accuracyPreset, "75%", StringComparison.OrdinalIgnoreCase))
            {
                return 2.0f;
            }

            return 1.0f;
        }
    }
}

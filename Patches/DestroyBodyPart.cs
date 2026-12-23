using System;
using System.Reflection;
using SPT.Reflection.Patching;
using RDPrint.DadGamerMode;
using EFT;
using EFT.HealthSystem;
using HarmonyLib;

namespace RDPrint.DadGamerMode.Patches
{
    internal class DestroyBodyPartPatch : ModulePatch
    {
        private static readonly EBodyPart[] critBodyParts = { EBodyPart.Stomach, EBodyPart.Head, EBodyPart.Chest };

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), "DestroyBodyPart");
        }

        [PatchPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool Prefix(ActiveHealthController __instance, EBodyPart bodyPart)
        {
            try
            {
                // Only care about your player
                if (HealthHelpers.IsLocalPlayer(__instance))
                {
                    if (dadGamerPlugin.Godmode.Value)
                    {
                        return false;
                    }

                    if (bodyPart == EBodyPart.Head && dadGamerPlugin.IgnoreHeadShotDamage.Value)
                    {
                        return false;
                    }

                    // If CODMode is enabled and bleeding damage is disabled
                    if (dadGamerPlugin.CODModeToggle.Value && !dadGamerPlugin.CODBleedingDamageToggle.Value)
                    {
                        return false;
                    }

                    // If bleeding damage is enabled, we don't want to destroy critical body parts
                    if (dadGamerPlugin.CODModeToggle.Value && dadGamerPlugin.CODBleedingDamageToggle.Value)
                    {
                        if (Array.Exists(critBodyParts, element => element == bodyPart))
                        {
                            return false;
                        }
                    }

                    // If keep1Health is enabled
                    if (dadGamerPlugin.Keep1Health.Value && HealthHelpers.IsKeep1HealthProtected(bodyPart))
                    {
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            return true;
        }
    }

    internal class TryToKillAfterDestroyPartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), "TryToKillAfterDestroyPart");
        }

        [PatchPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool Prefix(ActiveHealthController __instance, EBodyPart bodyPart)
        {
            try
            {
                if (!HealthHelpers.IsLocalPlayer(__instance))
                {
                    return true;
                }

                if (dadGamerPlugin.Godmode.Value)
                {
                    return false;
                }

                if (bodyPart == EBodyPart.Head && dadGamerPlugin.IgnoreHeadShotDamage.Value)
                {
                    return false;
                }

                if (dadGamerPlugin.Keep1Health.Value)
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            return true;
        }
    }

    internal class KillPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), "Kill");
        }

        [PatchPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool Prefix(ActiveHealthController __instance)
        {
            try
            {
                if (!HealthHelpers.IsLocalPlayer(__instance))
                {
                    return true;
                }

                if (dadGamerPlugin.Godmode.Value || dadGamerPlugin.Keep1Health.Value)
                {
                    return false;
                }

                if (dadGamerPlugin.CODModeToggle.Value && !dadGamerPlugin.CODBleedingDamageToggle.Value)
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            return true;
        }
    }
}

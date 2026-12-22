using System;
using System.Reflection;
using SPT.Reflection.Patching;
using RDPrint.DadGamerMode;
using EFT.Ballistics;
using EFT.HealthSystem;
using HarmonyLib;

namespace RDPrint.DadGamerMode.Patches
{
    internal class ApplyDamage : ModulePatch
    {
        private static ActiveHealthController healthController;
        private static ValueStruct currentHealth;
        private static bool potentialHealthLowerThanMinimum;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), "ApplyDamage");
        }

        [PatchPrefix]
        private static bool Prefix(ActiveHealthController __instance, EBodyPart bodyPart, ref float damage, DamageInfo damageInfo, ref float __result)
        {
            try
            {
                if (__instance.Player != null && __instance.Player.IsYourPlayer)
                {
                    healthController = __instance.Player.ActiveHealthController;
                    currentHealth = healthController.GetBodyPartHealth(bodyPart, false);

                    // Just set damage to 0 and skip original ApplyDamage for GodMode
                    if (dadGamerPlugin.Godmode.Value)
                    {
                        damage = 0f;
                        __result = 0f;
                        return false;
                    }

                    // If headshot damage ignore it
                    if (bodyPart == EBodyPart.Head && dadGamerPlugin.IgnoreHeadShotDamage.Value)
                    {
                        damage = 0f;
                        __result = 0f;
                        return false;
                    }

                    // Apply custom headshot percentage (overrides all-body percentage) or all-body percentage
                    if (bodyPart == EBodyPart.Head && dadGamerPlugin.PercentageHeadShotDamageOnly.Value)
                    {
                        damage = damage * ((float)dadGamerPlugin.CustomHeadDamageModeVal.Value / 100f);
                    }
                    else if (dadGamerPlugin.CustomDamageModeVal.Value != 100)
                    {
                        damage = damage * ((float)dadGamerPlugin.CustomDamageModeVal.Value / 100f);
                    }

                    bool protectPart = dadGamerPlugin.Keep1HealthSelection.Value == "All"
                        || (dadGamerPlugin.Keep1HealthSelection.Value == "Head And Thorax"
                            && (bodyPart == EBodyPart.Head || bodyPart == EBodyPart.Chest));

                    // If keep 1 health enabled, ensure health does not drop to or below minimum
                    if (dadGamerPlugin.Keep1Health.Value && protectPart)
                    {
                        potentialHealthLowerThanMinimum = (currentHealth.Current - damage) <= currentHealth.Minimum;
                        if (potentialHealthLowerThanMinimum)
                        {
                            damage = 0f;
                            __result = 0f;
                            return false;
                        }

                        if (currentHealth.AtMinimum && !dadGamerPlugin.CODModeToggle.Value)
                        {
                            damage = 0f;
                            __result = 0f;
                            return false;
                        }
                    }
                }
                else
                {
                    // Multiply damage by multiplier for non-local players (enemies)
                    if (__instance.Player != null)
                    {
                        damage = damage * dadGamerPlugin.enemyDamageMultiplier.Value;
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
}

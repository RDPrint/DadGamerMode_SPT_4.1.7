using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    internal class DoContusionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), nameof(ActiveHealthController.DoContusion));
        }

        [PatchPrefix]
        private static bool Prefix(ActiveHealthController __instance)
        {
            try
            {
                if (dadGamerPlugin.NoConcussionBlurTunnelVision.Value && HealthHelpers.IsLocalPlayer(__instance))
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

    internal class DoStunPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), nameof(ActiveHealthController.DoStun));
        }

        [PatchPrefix]
        private static bool Prefix(ActiveHealthController __instance)
        {
            try
            {
                if (dadGamerPlugin.NoConcussionBlurTunnelVision.Value && HealthHelpers.IsLocalPlayer(__instance))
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

    internal class EffectsControllerUpdatePatch : ModulePatch
    {
        private static readonly AccessTools.FieldRef<EffectsController, CC_RadialBlur> RadialBlurRef =
            AccessTools.FieldRefAccess<EffectsController, CC_RadialBlur>("cc_RadialBlur_0");
        private static readonly AccessTools.FieldRef<EffectsController, CC_FastVignette> VignetteRef =
            AccessTools.FieldRefAccess<EffectsController, CC_FastVignette>("cc_FastVignette_0");
        private static readonly AccessTools.FieldRef<EffectsController, CC_DoubleVision> DoubleVisionRef =
            AccessTools.FieldRefAccess<EffectsController, CC_DoubleVision>("cc_DoubleVision_0");
        private static readonly AccessTools.FieldRef<EffectsController, FastBlur> FastBlurRef =
            AccessTools.FieldRefAccess<EffectsController, FastBlur>("_blur");
        private static readonly AccessTools.FieldRef<FastBlur, float> FastBlurPowerRef =
            AccessTools.FieldRefAccess<FastBlur, float>("_power");

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(EffectsController), nameof(EffectsController.Update));
        }

        [PatchPostfix]
        private static void Postfix(EffectsController __instance)
        {
            try
            {
                if (__instance == null || !dadGamerPlugin.NoConcussionBlurTunnelVision.Value)
                {
                    return;
                }

                CC_RadialBlur radialBlur = RadialBlurRef(__instance);
                if (radialBlur != null)
                {
                    radialBlur.amount = 0f;
                }

                CC_FastVignette vignette = VignetteRef(__instance);
                if (vignette != null)
                {
                    vignette.darkness = 0f;
                }

                CC_DoubleVision doubleVision = DoubleVisionRef(__instance);
                if (doubleVision != null)
                {
                    doubleVision.amount = 0f;
                }

                FastBlur blur = FastBlurRef(__instance);
                if (blur != null)
                {
                    blur._value = 0f;
                    FastBlurPowerRef(blur) = 0f;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }
    }

    internal class RecalculateEquipmentParamsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.RecalculateEquipmentParams));
        }

        [PatchPostfix]
        private static void Postfix(Player __instance)
        {
            try
            {
                if (__instance == null || !__instance.IsYourPlayer || !dadGamerPlugin.NoArmorPenalties.Value)
                {
                    return;
                }

                __instance.RemoveStateSpeedLimit(Player.ESpeedLimit.Armor);
                __instance.RemoveMouseSensitivityModifier(Player.EMouseSensitivityModifier.Armor);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }

        internal static void RefreshLocalPlayerEquipmentParams()
        {
            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance == null)
            {
                return;
            }

            Player mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            if (mainPlayer != null)
            {
                mainPlayer.RecalculateEquipmentParams();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using RDPrint.DadGamerMode.Features;
using EFT;
using EFT.CameraControl;
using EFT.Interactive;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    internal static class MiscHelpers
    {
        internal static bool IsLocalPlayer(Player player)
        {
            return player != null && player.IsYourPlayer;
        }

        internal static void AddKeylessUnlockAction(GamePlayerOwner owner, WorldInteractiveObject wio, List<InteractionAction> actions)
        {
            for (int i = 0; i < actions.Count; i++)
            {
                InteractionAction existing = actions[i];
                if (existing != null && string.Equals(existing.Name, "Unlock", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            var action = new InteractionAction
            {
                Name = "Unlock",
                Disabled = !wio.Operatable,
                Action = () =>
                {
                    if (wio == null || wio.DoorState != EDoorState.Locked)
                    {
                        return;
                    }

                    owner?.Player?.MovementContext?.ResetCanUsePropState();
                    wio.LockForInteraction();
                    wio.Unlock();
                }
            };

            actions.Add(action);
        }
    }

    internal class UnlockAnyDoorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InteractionContextHelper), nameof(InteractionContextHelper.TryAddUnlock));
        }

        [PatchPostfix]
        private static void Postfix(GamePlayerOwner owner, WorldInteractiveObject worldInteractiveObject, List<InteractionAction> actions, ref IResult __result)
        {
            try
            {
                if (!dadGamerPlugin.UnlockAnyDoor.Value || __result == null || __result.Succeed)
                {
                    return;
                }

                if (owner == null || !MiscHelpers.IsLocalPlayer(owner.Player) || worldInteractiveObject == null || actions == null)
                {
                    return;
                }

                if (string.IsNullOrEmpty(worldInteractiveObject.KeyId) || worldInteractiveObject.DoorState != EDoorState.Locked)
                {
                    return;
                }

                MiscHelpers.AddKeylessUnlockAction(owner, worldInteractiveObject, actions);
                __result = new SuccessfulResult();
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }
    }

    internal class UnlockAnyKeycardDoorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InteractionContextHelper), nameof(InteractionContextHelper.GetAvailableActions),
                new[] { typeof(GamePlayerOwner), typeof(KeycardDoor), typeof(bool) });
        }

        [PatchPostfix]
        private static void Postfix(GamePlayerOwner owner, KeycardDoor door, bool isProxy, AvailableInteractionState __result)
        {
            try
            {
                if (!dadGamerPlugin.UnlockAnyDoor.Value || !isProxy || __result == null || __result.Actions == null)
                {
                    return;
                }

                if (owner == null || !MiscHelpers.IsLocalPlayer(owner.Player) || door == null || door.DoorState != EDoorState.Locked)
                {
                    return;
                }

                if (string.IsNullOrEmpty(door.KeyId))
                {
                    return;
                }

                MiscHelpers.AddKeylessUnlockAction(owner, door, __result.Actions);
                if (__result.Actions.Count > 0)
                {
                    __result.Error = null;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }
    }

    internal class PredatorCameraNightVisionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerCameraController), "method_4");
        }

        [PatchPrefix]
        private static bool Prefix(PlayerCameraController __instance)
        {
            if (PredatorVisionComponent.IsCustomVisionActive && __instance != null && MiscHelpers.IsLocalPlayer(__instance.Player))
            {
                return false;
            }

            return true;
        }
    }

    internal class PredatorCameraThermalVisionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerCameraController), "method_5");
        }

        [PatchPrefix]
        private static bool Prefix(PlayerCameraController __instance)
        {
            if (PredatorVisionComponent.IsCustomVisionActive && __instance != null && MiscHelpers.IsLocalPlayer(__instance.Player))
            {
                return false;
            }

            return true;
        }
    }
}

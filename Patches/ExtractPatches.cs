using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using CommonAssets.Scripts.Game;
using EFT;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    internal static class ExtractHelpers
    {
        internal static bool HasLocalPlayer(ExfiltrationPoint point)
        {
            if (point == null || point.Entered == null)
            {
                return false;
            }

            foreach (Player p in point.Entered)
            {
                if (p != null && p.IsYourPlayer)
                {
                    return true;
                }
            }

            return false;
        }

        internal static void EnableScavPointsForLocalPlayer(ExfiltrationController controller)
        {
            if (!dadGamerPlugin.UseAnyExtractionPoint.Value || controller == null)
            {
                return;
            }

            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance == null)
            {
                return;
            }

            Player mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            string profileId = mainPlayer != null ? mainPlayer.ProfileId : null;

            ScavExfiltrationPoint[] scavPoints = controller.ScavExfiltrationPoints;
            if (scavPoints == null)
            {
                return;
            }

            foreach (ScavExfiltrationPoint scavPoint in scavPoints)
            {
                if (scavPoint == null || scavPoint.Settings == null || string.IsNullOrEmpty(scavPoint.Settings.Name))
                {
                    continue;
                }

                if (scavPoint is SharedExfiltrationPoint)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(profileId) && scavPoint.EligibleIds != null && !scavPoint.EligibleIds.Contains(profileId))
                {
                    scavPoint.EligibleIds.Add(profileId);
                }

                if (scavPoint.Status == EExfiltrationStatus.NotPresent)
                {
                    scavPoint.SetStatusLogged(EExfiltrationStatus.RegularMode, "DadGamerMode");
                }
            }
        }

        private static readonly FieldInfo ExtractionTimersDictField = AccessTools.Field(typeof(ExtractionTimersPanel), "_timers");

        internal static void RefreshInRaid()
        {
            ExfiltrationController controller = ExfiltrationController.Instance;
            if (controller == null || !Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance == null)
            {
                return;
            }

            Player mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            if (mainPlayer == null || mainPlayer.Profile == null)
            {
                return;
            }

            EnableScavPointsForLocalPlayer(controller);

            AbstractGame game = UnityEngine.Object.FindObjectOfType<AbstractGame>();
            GameUI gameUi = UnityEngine.Object.FindObjectOfType<GameUI>();
            if (game != null && game.GameTimer != null && gameUi != null && gameUi.TimerPanel != null)
            {
                if (ExtractionTimersDictField != null &&
                    ExtractionTimersDictField.GetValue(gameUi.TimerPanel) is Dictionary<string, EFT.UI.BattleTimer.ExitTimerPanel> existingTimers)
                {
                    foreach (var kvp in existingTimers)
                    {
                        if (kvp.Value != null)
                        {
                            kvp.Value.Close();
                            UnityEngine.Object.Destroy(kvp.Value.gameObject);
                        }
                    }
                    existingTimers.Clear();
                }

                ExfiltrationPoint[] points = controller.EligiblePoints(mainPlayer.Profile);
                SecretExfiltrationPoint[] secretPoints = controller.SecretEligiblePoints();
                float seconds = game.GameTimer.EscapeDateTime.HasValue
                    ? Math.Max(0f, game.GameTimer.EscapeTimeSeconds())
                    : (game.GameTimer.SessionTime.HasValue ? (float)game.GameTimer.SessionTime.Value.TotalSeconds : 0f);
                gameUi.TimerPanel.SetTime(
                    DateTime.UtcNow,
                    mainPlayer.Side,
                    seconds,
                    points,
                    secretPoints);
            }
        }
    }

    internal class InitAllExfiltrationPointsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ExfiltrationController), nameof(ExfiltrationController.InitAllExfiltrationPoints));
        }

        [PatchPostfix]
        private static void Postfix(ExfiltrationController __instance)
        {
            try
            {
                ExtractHelpers.EnableScavPointsForLocalPlayer(__instance);
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }
    }

    internal class EligiblePointsByStringPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ExfiltrationController), nameof(ExfiltrationController.EligiblePoints), new[] { typeof(string) });
        }

        [PatchPostfix]
        private static void Postfix(ExfiltrationController __instance, ref ExfiltrationPoint[] __result)
        {
            try
            {
                if (!dadGamerPlugin.UseAnyExtractionPoint.Value || __instance == null)
                {
                    return;
                }

                ExtractHelpers.EnableScavPointsForLocalPlayer(__instance);

                var combined = new List<ExfiltrationPoint>();
                var seen = new HashSet<ExfiltrationPoint>();

                if (__instance.ExfiltrationPoints != null)
                {
                    foreach (ExfiltrationPoint ep in __instance.ExfiltrationPoints)
                    {
                        if (ep == null || ep.Settings == null || string.IsNullOrEmpty(ep.Settings.Name))
                        {
                            continue;
                        }

                        if (ep.Settings.Chance <= 0f || ep.Status == EExfiltrationStatus.NotPresent)
                        {
                            continue;
                        }

                        if (seen.Add(ep))
                        {
                            combined.Add(ep);
                        }
                    }
                }

                if (__instance.ScavExfiltrationPoints != null)
                {
                    foreach (ScavExfiltrationPoint sep in __instance.ScavExfiltrationPoints)
                    {
                        if (sep == null || sep.Settings == null || string.IsNullOrEmpty(sep.Settings.Name))
                        {
                            continue;
                        }

                        if (sep.Status == EExfiltrationStatus.NotPresent)
                        {
                            continue;
                        }

                        if (seen.Add(sep))
                        {
                            combined.Add(sep);
                        }
                    }
                }

                if (combined.Count > 0)
                {
                    __result = combined.ToArray();
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }
        }
    }

    internal class ExfilInfiltrationMatchPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ExfiltrationPoint), nameof(ExfiltrationPoint.InfiltrationMatch));
        }

        [PatchPrefix]
        private static bool Prefix(Player player, ref bool __result)
        {
            if (dadGamerPlugin.UseAnyExtractionPoint.Value && player != null && player.IsYourPlayer)
            {
                __result = true;
                return false;
            }

            return true;
        }
    }

    internal class ScavExfilInfiltrationMatchPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ScavExfiltrationPoint), nameof(ScavExfiltrationPoint.InfiltrationMatch));
        }

        [PatchPrefix]
        private static bool Prefix(Player player, ref bool __result)
        {
            if (dadGamerPlugin.UseAnyExtractionPoint.Value && player != null && player.IsYourPlayer)
            {
                __result = true;
                return false;
            }

            return true;
        }
    }

    internal class SharedExfilInfiltrationMatchPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(SharedExfiltrationPoint), nameof(SharedExfiltrationPoint.InfiltrationMatch));
        }

        [PatchPrefix]
        private static bool Prefix(Player player, ref bool __result)
        {
            if (dadGamerPlugin.UseAnyExtractionPoint.Value && player != null && player.IsYourPlayer)
            {
                __result = true;
                return false;
            }

            return true;
        }
    }

    internal class ScavCooperationUpdateStatusPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ScavCooperationRequirement), nameof(ScavCooperationRequirement.UpdateStatus));
        }

        [PatchPrefix]
        private static bool Prefix(ExfiltrationPoint point)
        {
            try
            {
                if (!dadGamerPlugin.UseAnyExtractionPoint.Value || point == null)
                {
                    return true;
                }

                bool hasLocal = ExtractHelpers.HasLocalPlayer(point);
                point.SetStatusLogged(
                    hasLocal ? EExfiltrationStatus.Countdown : EExfiltrationStatus.UncompleteRequirements,
                    "CooperationRequirement");
                return false;
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            }

            return true;
        }
    }

    internal class ScavCooperationMetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ScavCooperationRequirement), nameof(ScavCooperationRequirement.Met));
        }

        [PatchPrefix]
        private static bool Prefix(Player player, ref bool __result)
        {
            if (dadGamerPlugin.UseAnyExtractionPoint.Value && player != null && player.IsYourPlayer)
            {
                __result = true;
                return false;
            }

            return true;
        }
    }
}

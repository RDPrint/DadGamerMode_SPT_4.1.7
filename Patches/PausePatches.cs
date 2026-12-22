using System;
using System.Reflection;
using RDPrint.DadGamerMode.Features;
using EFT;
using EFT.HealthSystem;
using EFT.UI.BattleTimer;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    internal class PauseWorldTickPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), "DoWorldTick");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }

    internal class PauseOtherWorldTickPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), "DoOtherWorldTick");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }

    internal class PauseLateUpdateWorldPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), "LateUpdateWorld");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }

    internal class PauseHealthUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ActiveHealthController), "ManualUpdate");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }

    internal class PauseEndByTimerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(EndByTimerScenario), "Update");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }

    internal class PauseGameTimerPastTimePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameTimer), "GetPastTime");
        }

        [PatchPrefix]
        private static bool Prefix(ref TimeSpan __result)
        {
            if (PauseComponent.IsPaused)
            {
                __result = PauseComponent.FrozenPastTime;
                return false;
            }

            return true;
        }
    }

    internal class PauseTimerPanelPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TimerPanel), "UpdateTimer");
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            return !PauseComponent.IsPaused;
        }
    }
}
using System.Reflection;
using System.Threading.Tasks;
using RDPrint.DadGamerMode;
using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    // Hideout upgrades: patch AreaData.InitConstructing (formerly obfuscated method_0)
    internal class InstantConstructionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AreaData), "InitConstructing", new[] { typeof(int), typeof(bool) });
        }

        [PatchPrefix]
        private static bool Prefix(ref Task __result, AreaData __instance, int timestamp, bool alreadyUnderConstructing)
        {
            try
            {
                if (dadGamerPlugin.InstantConstructionEnabled.Value)
                {
                    if (__instance == null)
                    {
                        __result = Task.CompletedTask;
                        return false;
                    }

                    __result = InstantCompleteConstruction(__instance, timestamp);
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                dadGamerPlugin.Logger?.LogError(ex);
            }

            return true;
        }

        private static async Task InstantCompleteConstruction(AreaData __instance, int timestamp)
        {
            try
            {
                await Task.Yield();

                if (__instance == null || __instance.CurrentStage == null)
                {
                    return;
                }

                Stage currentStage = __instance.CurrentStage;
                currentStage.Waiting = false;
                __instance.Status = (__instance.CurrentLevel > 0) ? EAreaStatus.ReadyToInstallUpgrade : EAreaStatus.ReadyToInstallConstruct;
                currentStage.ActionGoing = false;
                currentStage.ActionReady = true;
            }
            catch (System.Exception ex)
            {
                dadGamerPlugin.Logger?.LogError(ex);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Reflection;
using RDPrint.DadGamerMode;
using EFT.Hideout;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace RDPrint.DadGamerMode.Patches
{
    // Patch for ItemsProducerBase.Update (formerly obfuscated GClass1931.Update)
    internal class InstantUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemsProducerBase), "Update");
        }

        [PatchPrefix]
        private static bool Prefix(ItemsProducerBase __instance, float deltaTime)
        {
            try
            {
                if (dadGamerPlugin.InstantProductionEnabled.Value)
                {
                    if (__instance == null || __instance.ProducingItems == null)
                    {
                        return true;
                    }

                    // Filter itemsToComplete by removing bitcoin farm and fuel
                    List<KeyValuePair<string, ProducingItemController>> itemsToComplete =
                        new List<KeyValuePair<string, ProducingItemController>>(__instance.ProducingItems);
                    itemsToComplete.RemoveAll(x => x.Key == "5d5589c1f934db045e6c5492" || x.Key == "5d5c205bd582a50d042a3c0e");

                    foreach (var kvp in itemsToComplete)
                    {
                        BaseHideoutScheme scheme;
                        if (__instance.Schemes != null && __instance.Schemes.TryGetValue(kvp.Key, out scheme))
                        {
                            __instance.CompleteProduction(kvp.Value, scheme);
                        }
                    }

                    // Allow normal update processing for Bitcoin/excluded items
                    return true;
                }
            }
            catch (Exception ex)
            {
                dadGamerPlugin.Logger?.LogError(ex);
            }

            return true;
        }
    }

    internal static class ItemsProducerExtensions
    {
        public static void CompleteProduction(this ItemsProducerBase __instance, ProducingItemController producingItem, BaseHideoutScheme scheme)
        {
            if (__instance == null || producingItem == null || scheme == null)
            {
                dadGamerPlugin.Logger.LogError("CompleteProduction: __instance, producingItem, or scheme is null.");
                return;
            }

            try
            {
                if (producingItem._producingProcess == null)
                {
                    dadGamerPlugin.Logger.LogError("CompleteProduction: producingItem._producingProcess is null.");
                    return;
                }

                // Set the Progress property to 1.0 (complete)
                producingItem._producingProcess.Progress = 1.0;

                Item item = __instance.CreateCompleteItem(scheme);
                if (item == null)
                {
                    dadGamerPlugin.Logger.LogError("CompleteProduction: item is null.");
                    return;
                }

                if (__instance.ProducingItems != null && __instance.ProducingItems.ContainsKey(producingItem.SchemeId))
                {
                    __instance.BeforeProductionComplete(producingItem.SchemeId);
                    __instance.CompleteItemsStorage.AddItem(scheme._id, item);
                    __instance.ProducingItems.Remove(producingItem.SchemeId);
                    __instance.SetDetailsData();
                }
                else
                {
                    dadGamerPlugin.Logger.LogError(string.Format("SchemeId {0} not found in ProducingItems.", producingItem.SchemeId));
                }
            }
            catch (Exception ex)
            {
                dadGamerPlugin.Logger.LogError(string.Format("Unexpected error during CompleteProduction: {0}", ex.Message));
            }
        }
    }
}

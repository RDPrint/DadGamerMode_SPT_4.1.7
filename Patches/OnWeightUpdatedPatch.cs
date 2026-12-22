using System.Reflection;
using SPT.Reflection.Patching;
using RDPrint.DadGamerMode;
using EFT.InventoryLogic;
using HarmonyLib;

namespace RDPrint.DadGamerMode.Patches
{
    // EFT 40743 (SPT 4.1.7): EquipmentClass is EFT.InventoryLogic.InventoryEquipment and the
    // weight calculation helper is InventoryEquipment.GetTotalWeight(IEnumerable<Slot>).
    // Scaling the result in a postfix avoids reimplementing internal slot weight delegates.
    internal class OnWeightUpdatedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InventoryEquipment), "GetTotalWeight");
        }

        [PatchPostfix]
        internal static void Postfix(ref float __result)
        {
            int totalWeightReduction = dadGamerPlugin.totalWeightReductionPercentage.Value;
            if (totalWeightReduction == 100)
            {
                return;
            }

            // Convert percentage to factor: 0% -> 0x weight, 100% -> 1x weight
            __result *= totalWeightReduction / 100f;
        }
    }
}

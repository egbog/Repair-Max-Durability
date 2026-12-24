using EFT.UI;
using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.Repairing;
using SPTushonka.Reflection.Patching;

namespace _RepairMaxDurability.Patches;

public class ShowRepairWindowPatch : ModulePatch {
    protected override MethodBase GetTargetMethod() {
        return typeof(DefaultRepairStrategy).GetConstructor([typeof(Item), typeof(RepairController)]);
    }

    [PatchPostfix]
    public static void Postfix(DefaultRepairStrategy __instance) {
        var collections = __instance.RepairKitsCollections;
        for (int i = collections.Count - 1; i >= 0; i--) {
            if (collections[i].RepairerId == Plugin.KitId) {
                collections.RemoveAt(i);
            }
        }

        // the constructor may have already selected our kit
		__instance.CurrentRepairer = __instance.Repairers.FirstOrDefault();
    }
}

public class RepairerParametersPanelRefreshPatch : ModulePatch {
    protected override MethodBase GetTargetMethod() {
        return typeof(RepairerParametersPanel).GetMethod("AddRepairKit", BindingFlags.Instance | BindingFlags.Public);
    }

    [PatchPrefix]
    public static bool Prefix(RepairKit repairKit) {
        return repairKit.RepairKitTemplate._id != Plugin.KitId;
    }
}
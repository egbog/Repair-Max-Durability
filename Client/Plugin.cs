/* LICENSE:
 * MIT
 *
 * AUTHOR:
 * egbog
 * */

using _RepairMaxDurability.Patches;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;

namespace _RepairMaxDurability;

[BepInPlugin("com.egbog.repairmaxdurability", "RepairMaxDurability", "2.3.0")]
[BepInProcess("EscapeFromTarkov.exe")]
public class Plugin : BasePlugin {
    public static          ManualLogSource LOG;
    public static readonly MongoID         KitId = "86afd148ac929e6eddc5e370";

    public override void Load() {
        LOG = Log;
        // Plugin startup logic
        LOG.LogInfo($"Plugin {MetadataHelper.GetMetadata(this).GUID} is loaded!");

        new RepairMaxDurabilityPatch().Enable();
        new RepairerParametersPanelRefreshPatch().Enable();
        new ShowRepairWindowPatch().Enable();
    }
}
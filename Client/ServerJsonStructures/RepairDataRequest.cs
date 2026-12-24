using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace _RepairMaxDurability.ServerJsonStructures;

public class ItemEventRequest {
    [JsonPropertyName("data")]
    public List<RepairAction> Data { get; set; }
    [JsonPropertyName("tm")]
    public long Tm { get; set; }
    [JsonPropertyName("reload")]
    public int Reload { get; set; }
}

public class RepairAction {
    [JsonPropertyName("Action")]
    public string Action { get; set; } = "MaxDuraRepair";
    [JsonPropertyName("item")]
    public string Item { get; set; } // weapon id
    [JsonPropertyName("kit")]
    public string Kit { get; set; } // kit id
}
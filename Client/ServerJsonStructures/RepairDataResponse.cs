using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace _RepairMaxDurability.ServerJsonStructures;

public class ServerResponse<T> {
    [JsonPropertyName("err")]
    public int Err { get; set; }
    [JsonPropertyName("errmsg")]
    public string ErrorMessage { get; set; }
    [JsonPropertyName("data")]
    public T Data { get; set; }
}

public class ItemEventData {
    [JsonPropertyName("warnings")]
    public List<Warning> Warnings { get; set; }
    [JsonPropertyName("profileChanges")]
    public Dictionary<string, ProfileChange> ProfileChanges { get; set; }
}

public class ProfileChange {
    [JsonPropertyName("items")]
    public ItemChanges Items { get; set; }
}

public class ItemChanges {
    [JsonPropertyName("change")]
    public List<Items> Change { get; set; } // ← reuse your existing item POCO
}

public class Warning {
    [JsonPropertyName("errmsg")]
    public string ErrorMessage { get; set; }
}

public record Items {
    [JsonPropertyName("_id")]
    public string Id { get; set; }
    [JsonPropertyName("upd")]
    public Upd Upd { get; set; }
}

public record Upd {
    public Repairable Repairable { get; set; }
    public RepairKit  RepairKit  { get; set; }
}

public record Repairable {
    public float Durability    { get; set; }
    public float MaxDurability { get; set; }
}

public record RepairKit {
    public int Resource { get; set; }
}
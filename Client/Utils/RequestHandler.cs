using System;
using System.Text.Json;

namespace _RepairMaxDurability.Utils;

public class RequestHandler {
    public static T SendRequest<T>(string url, object data) {
        string serializedData       = JsonSerializer.Serialize(data);
        string response             = SPTushonka.Common.Http.RequestHandler.PostJson(url, serializedData);
        T      deserializedResponse = JsonSerializer.Deserialize<T>(response) ?? throw new Exception("Null response from server");

        return deserializedResponse;
    }
}
using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RecipeHider.Serializing;

public class QualityJsonConverter : JsonConverter<CraftingQuality>
{
    public override void WriteJson(JsonWriter writer, CraftingQuality value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("id");
        writer.WriteValue(value.id);
        writer.WritePropertyName("amount");
        writer.WriteValue(value.amount);
        writer.WriteEndObject();
    }

    public override CraftingQuality ReadJson(JsonReader reader, Type objectType, CraftingQuality existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null) return null;
        var obj = JObject.Load(reader);
        return new CraftingQuality((string)obj["id"], (float)obj["amount"]);
    }
}
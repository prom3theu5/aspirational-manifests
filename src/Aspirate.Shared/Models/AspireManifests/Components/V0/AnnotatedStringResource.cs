namespace Aspirate.Shared.Models.AspireManifests.Components.V0;

public class AnnotatedStringResource : Resource, IResourceWithValue
{
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("filter")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AnnotatedStringFilter? Filter { get; set; }
}

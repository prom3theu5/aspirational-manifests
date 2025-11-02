namespace Aspirate.Shared.Models.AspireManifests.Components.V0;

public enum AnnotatedStringFilter
{
    [JsonStringEnumMemberName("none")]
    None,

    [JsonStringEnumMemberName("uri")]
    UriFilter
}

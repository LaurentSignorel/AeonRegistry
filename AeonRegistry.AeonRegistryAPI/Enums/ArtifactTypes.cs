using System.Text.Json.Serialization;

namespace AeonRegistry.AeonRegistryAPI.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ArtifactTypes
{
    Weapon = 1,
    EnergySource = 2,
    CommunicationDevice = 3,
    Machine = 4,
    Tools = 5,
    Monolith = 6,
    Device = 7,
    Unknown = 99
}

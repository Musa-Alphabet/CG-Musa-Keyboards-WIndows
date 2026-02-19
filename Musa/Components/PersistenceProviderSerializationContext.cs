using System.Text.Json.Serialization;
using Musa.Abstractions;

namespace Musa.Components;

[JsonSerializable(typeof(CachedPreference))]
[JsonSerializable(typeof(InputType))]
internal partial class PersistenceProviderSerializationContext : JsonSerializerContext
{
}

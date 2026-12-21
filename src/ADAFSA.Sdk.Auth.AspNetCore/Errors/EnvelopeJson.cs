using System.Text.Json.Serialization;

namespace ADAFSA.Sdk.Auth.AspNetCore.Errors;

/// <summary>Source-generated serializer for <see cref="Envelope"/>: no reflection, camel case.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Envelope))]
internal sealed partial class EnvelopeJson : JsonSerializerContext;

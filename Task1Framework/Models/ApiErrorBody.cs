using System.Text.Json.Serialization;

namespace Task1Framework.Models;

public sealed class ApiErrorBody
{
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("message")]
    public required string Message { get; init; }

    [JsonPropertyName("requestId")]
    public required string RequestId { get; init; }
}

public sealed class ApiErrorEnvelope
{
    [JsonPropertyName("error")]
    public required ApiErrorBody Error { get; init; }
}

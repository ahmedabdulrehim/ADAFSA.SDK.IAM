using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace ADAFSA.Sdk.Auth.AspNetCore.Errors;

/// <summary>
/// Writes the body of a refusal. The common envelope schema belongs to the Common SRS, which was
/// not supplied (OQ-03); this seam lets it replace <see cref="MinimalErrorEnvelopeFormatter"/>.
/// </summary>
internal interface IErrorEnvelopeFormatter
{
    /// <summary>Writes the body. Status and headers are already set.</summary>
    Task WriteAsync(HttpResponse response, string errorCode, string correlationId, CancellationToken cancellationToken);
}

/// <summary>Interim body (SPEC-AUTH-005 section 8): <c>{"errorCode":"…","correlationId":"…"}</c>.</summary>
internal sealed class MinimalErrorEnvelopeFormatter : IErrorEnvelopeFormatter
{
    public Task WriteAsync(HttpResponse response, string errorCode, string correlationId, CancellationToken cancellationToken)
    {
        response.ContentType = "application/json; charset=utf-8";
        return JsonSerializer.SerializeAsync(response.Body, new Envelope(errorCode, correlationId), EnvelopeJson.Default.Envelope, cancellationToken);
    }
}

/// <summary>The interim body.</summary>
internal sealed record Envelope(string ErrorCode, string CorrelationId);

using System.Net;

namespace Shared.Web.Exceptions;

/// <summary>
/// Domain/business exception that carries a desired HTTP status code and
/// optional ProblemDetails extensions. Mapped to RFC 7807 responses by
/// <see cref="GlobalExceptionHandler"/>.
/// </summary>
public class BusinessException(
    HttpStatusCode statusCode,
    string message,
    Dictionary<string, object?>? extensions = null)
    : Exception(message)
{
    /// <summary>Desired HTTP status code for the response.</summary>
    public HttpStatusCode StatusCode { get; } = statusCode;

    /// <summary>Extra fields to include in the ProblemDetails response.</summary>
    public Dictionary<string, object?> Extensions { get; } = extensions ?? [];
}

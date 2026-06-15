using SemanticKernel.Domain.Models;

namespace SemanticKernel.Api.Models;

public sealed record ChatRequest(string SessionId, string Message);

public sealed record ChatResponse(string SessionId, string Reply);

public sealed record ResetSessionRequest(string SessionId);

public sealed record ChatInfoResponse(
    string Provider,
    string Model,
    IReadOnlyList<ChatSuggestion> Suggestions);

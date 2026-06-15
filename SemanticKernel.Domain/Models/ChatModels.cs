namespace SemanticKernel.Domain.Models;

public sealed record ChatSuggestion(string Label, string Prompt);

public sealed record RagSearchResult(string Plugin, string Content, double Score);

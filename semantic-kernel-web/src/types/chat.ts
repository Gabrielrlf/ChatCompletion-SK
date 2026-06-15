export type MessageRole = 'user' | 'assistant'

export interface ChatMessage {
  id: string
  role: MessageRole
  content: string
}

export interface ChatSuggestion {
  label: string
  prompt: string
}

export interface ChatInfoResponse {
  provider: string
  model: string
  suggestions: ChatSuggestion[]
}

export interface ChatResponse {
  sessionId: string
  reply: string
}

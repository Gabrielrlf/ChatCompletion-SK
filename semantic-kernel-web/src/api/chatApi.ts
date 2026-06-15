import type { ChatInfoResponse, ChatResponse } from '../types/chat'

const apiBase = import.meta.env.VITE_API_URL ?? ''

async function parseError(response: Response): Promise<string> {
  try {
    const data = (await response.json()) as { error?: string }
    return data.error ?? `Erro HTTP ${response.status}`
  } catch {
    return `Erro HTTP ${response.status}`
  }
}

export async function fetchChatInfo(): Promise<ChatInfoResponse> {
  const response = await fetch(`${apiBase}/api/chat/info`)

  if (!response.ok) {
    throw new Error(await parseError(response))
  }

  return response.json() as Promise<ChatInfoResponse>
}

export async function sendChatMessage(
  sessionId: string,
  message: string,
): Promise<ChatResponse> {
  const response = await fetch(`${apiBase}/api/chat`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ sessionId, message }),
  })

  if (!response.ok) {
    throw new Error(await parseError(response))
  }

  return response.json() as Promise<ChatResponse>
}

export async function resetChatSession(sessionId: string): Promise<void> {
  const response = await fetch(`${apiBase}/api/chat/reset`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ sessionId }),
  })

  if (!response.ok) {
    throw new Error(await parseError(response))
  }
}

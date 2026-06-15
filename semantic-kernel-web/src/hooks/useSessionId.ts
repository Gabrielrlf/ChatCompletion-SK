import { useEffect, useState } from 'react'

const storageKey = 'semantic-kernel-session-id'

function createSessionId(): string {
  return crypto.randomUUID()
}

export function useSessionId(): string {
  const [sessionId] = useState(() => {
    const stored = localStorage.getItem(storageKey)
    if (stored) {
      return stored
    }

    const id = createSessionId()
    localStorage.setItem(storageKey, id)
    return id
  })

  useEffect(() => {
    localStorage.setItem(storageKey, sessionId)
  }, [sessionId])

  return sessionId
}

export function rotateSessionId(): string {
  const id = createSessionId()
  localStorage.setItem(storageKey, id)
  return id
}

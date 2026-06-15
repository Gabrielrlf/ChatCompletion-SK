import { useEffect, useRef, useState } from 'react'
import { fetchChatInfo, resetChatSession, sendChatMessage } from './api/chatApi'
import { ChatInput } from './components/ChatInput'
import { ChatMessage } from './components/ChatMessage'
import { rotateSessionId, useSessionId } from './hooks/useSessionId'
import type { ChatMessage as ChatMessageType, ChatSuggestion } from './types/chat'
import './App.css'

function createMessage(role: ChatMessageType['role'], content: string): ChatMessageType {
  return {
    id: crypto.randomUUID(),
    role,
    content,
  }
}

function App() {
  const initialSessionId = useSessionId()
  const [sessionId, setSessionId] = useState(initialSessionId)
  const [messages, setMessages] = useState<ChatMessageType[]>([
    createMessage(
      'assistant',
      'Olá! Sou seu assistente com function calling. Pergunte sobre clima, horário, cálculos ou produtos.',
    ),
  ])
  const [suggestions, setSuggestions] = useState<ChatSuggestion[]>([])
  const [provider, setProvider] = useState('Groq')
  const [model, setModel] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const messagesEndRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    fetchChatInfo()
      .then((info) => {
        setProvider(info.provider)
        setModel(info.model)
        setSuggestions(info.suggestions)
      })
      .catch((err: Error) => setError(err.message))
  }, [])

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages, loading])

  const handleSend = async (text: string) => {
    setError(null)
    setMessages((current) => [...current, createMessage('user', text)])
    setLoading(true)

    try {
      const response = await sendChatMessage(sessionId, text)
      setMessages((current) => [...current, createMessage('assistant', response.reply)])
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Erro inesperado.'
      setError(message)
      setMessages((current) => [...current, createMessage('assistant', `Erro: ${message}`)])
    } finally {
      setLoading(false)
    }
  }

  const handleReset = async () => {
    setError(null)
    setLoading(true)

    try {
      await resetChatSession(sessionId)
      const newSessionId = rotateSessionId()
      setSessionId(newSessionId)
      setMessages([
        createMessage(
          'assistant',
          'Conversa reiniciada. Como posso ajudar?',
        ),
      ])
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Erro ao reiniciar conversa.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="app">
      <aside className="sidebar">
        <div className="brand">
          <span className="brand__dot" />
          <div>
            <h1>Semantic Kernel</h1>
            <p>Chatbot com function calling</p>
          </div>
        </div>

        <section className="panel">
          <h2>Provider</h2>
          <p>{provider}{model ? ` · ${model}` : ''}</p>
        </section>

        <section className="panel">
          <h2>RAG</h2>
          <p>Busca lexical por plugin, sem depender de embedding na Groq.</p>
        </section>

        <section className="panel">
          <h2>Functions</h2>
          <ul className="function-list">
            <li>Weather.get_weather</li>
            <li>Time.get_current_time</li>
            <li>Calculator.calculate</li>
            <li>Products.list_products</li>
            <li>Products.get_product_price</li>
          </ul>
        </section>

        <section className="panel">
          <h2>Sugestões</h2>
          <div className="suggestions">
            {suggestions.map((item) => (
              <button
                key={item.label}
                type="button"
                className="suggestion"
                disabled={loading}
                onClick={() => handleSend(item.prompt)}
              >
                {item.label}
              </button>
            ))}
          </div>
        </section>
      </aside>

      <main className="chat">
        <header className="chat__header">
          <div>
            <h2>Assistente</h2>
            <p>O modelo decide qual function chamar com base na sua pergunta.</p>
          </div>
          <button type="button" className="reset-button" onClick={handleReset} disabled={loading}>
            Nova conversa
          </button>
        </header>

        <div className="chat__messages">
          {messages.map((message) => (
            <ChatMessage key={message.id} message={message} />
          ))}

          {loading && (
            <div className="typing-indicator">
              <span />
              <span />
              <span />
            </div>
          )}

          <div ref={messagesEndRef} />
        </div>

        {error && <div className="chat__error">{error}</div>}

        <ChatInput disabled={loading} onSend={handleSend} />
      </main>
    </div>
  )
}

export default App

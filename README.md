# Semantic Kernel Chat

Assistente conversacional com **Microsoft Semantic Kernel**, **function calling** e **RAG por plugin**, usando **Groq** como provedor de LLM. O projeto inclui API REST, console interativo e frontend React.

## Funcionalidades

- Chat com function calling automático (o modelo decide qual função invocar)
- RAG lexical por plugin para enriquecer o contexto das respostas
- Plugins de exemplo: clima, horário, calculadora e catálogo de produtos
- Sessões de conversa persistentes na API
- Interface web com sugestões de perguntas

## Tecnologias

### Backend (.NET)

| Tecnologia | Uso |
|------------|-----|
| [.NET 10](https://dotnet.microsoft.com/) | Runtime e SDK |
| [Microsoft Semantic Kernel 1.77](https://github.com/microsoft/semantic-kernel) | Orquestração de IA, plugins e function calling |
| [Microsoft.SemanticKernel.Connectors.OpenAI](https://www.nuget.org/packages/Microsoft.SemanticKernel.Connectors.OpenAI) | Connector compatível com OpenAI apontado para a Groq |
| [ASP.NET Core Web API](https://learn.microsoft.com/aspnet/core) | API REST do chatbot |
| [Groq API](https://console.groq.com/) | Inferência LLM (`llama-3.3-70b-versatile`) |
| Clean Architecture | Separação em Domain, Application e Infrastructure |

### Frontend

| Tecnologia | Uso |
|------------|-----|
| [React 19](https://react.dev/) | Interface do chatbot |
| [TypeScript](https://www.typescriptlang.org/) | Tipagem estática |
| [Vite 8](https://vite.dev/) | Build tool e dev server |

### Ferramentas

- **NuGet** — pacotes .NET
- **npm** — dependências do frontend
- **Git** — controle de versão

## Arquitetura

```
semantic-kernel-web (React)  →  SemanticKernel.Api  →  Application  →  Domain
                                      ↓                      ↓
                               Infrastructure  ←  Groq + Semantic Kernel + RAG + Plugins
```

| Projeto | Responsabilidade |
|---------|------------------|
| `SemanticKernel.Domain` | Contratos (`IChatOrchestrator`, `IPluginRagService`) e modelos |
| `SemanticKernel.Application` | Casos de uso (`ChatApplicationService`) |
| `SemanticKernel.Infrastructure` | Groq, SK, plugins, RAG, DI |
| `SemanticKernel.Api` | Endpoints HTTP |
| `SemanticKernel.Console` | Host de terminal |
| `semantic-kernel-web` | UI do chat |

## Pré-requisitos

- [.NET SDK 10+](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/) (para o frontend)
- Conta e API Key na [Groq](https://console.groq.com/)

## Configuração

Copie o arquivo de exemplo e configure sua chave:

```powershell
copy .env.example .env
```

Variáveis de ambiente:

| Variável | Obrigatória | Padrão | Descrição |
|----------|-------------|--------|-----------|
| `GROQ_API_KEY` | Sim | — | Chave da API Groq |
| `GROQ_MODEL` | Não | `llama-3.3-70b-versatile` | Modelo de chat |

> **Importante:** nunca commite API keys. Use variáveis de ambiente ou User Secrets.

## Como executar

### 1. API (backend)

```powershell
$env:GROQ_API_KEY = "gsk_sua_chave"
dotnet run --project SemanticKernel.Api
```

A API sobe em `http://localhost:5130`.

### 2. Frontend (React)

```powershell
cd semantic-kernel-web
npm install
npm run dev
```

Acesse `http://localhost:5173`. O Vite faz proxy de `/api` para a API local.

### 3. Console (opcional)

```powershell
$env:GROQ_API_KEY = "gsk_sua_chave"
dotnet run --project SemanticKernel.Console
```

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/chat/info` | Provider, modelo e sugestões |
| `POST` | `/api/chat` | Envia mensagem (`sessionId`, `message`) |
| `POST` | `/api/chat/reset` | Reinicia a sessão |

## Plugins e RAG

Cada plugin possui uma base de conhecimento própria, indexada com busca lexical:

| Plugin | Functions | Exemplo de pergunta |
|--------|-----------|---------------------|
| Weather | `get_weather` | Qual o tempo em São Paulo? |
| Time | `get_current_time` | Que horas são em Tokyo? |
| Calculator | `calculate` | Quanto é 150 dividido por 3? |
| Products | `list_products`, `get_product_price` | Qual o preço do Mouse Wireless? |

## Build

```powershell
dotnet build Semantic-Kernel.slnx
```

```powershell
cd semantic-kernel-web
npm run build
```

## Estrutura do repositório

```
Semantic-Kernel/
├── SemanticKernel.Domain/
├── SemanticKernel.Application/
├── SemanticKernel.Infrastructure/
├── SemanticKernel.Api/
├── SemanticKernel.Console/
├── semantic-kernel-web/
├── Semantic-Kernel.slnx
├── .env.example
└── README.md
```

## Licença

Projeto de demonstração. Ajuste a licença conforme necessário antes de publicar.

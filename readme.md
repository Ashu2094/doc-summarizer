# Doc Summarizer

AI layer for Dealer Portal documents: summary, FAQ, key dates and Q&A with page citations.
Proof of concept, built step by step.

## Project layout

| Folder | What it holds |
|---|---|
| `src/DocSummarizer.Core` | Business types and interfaces (`ISummarizer`). No AI or database code. |
| `src/DocSummarizer.Infrastructure` | The swappable parts: LLM client (Gemini now, Claude later), database, PDF parsing. |
| `src/DocSummarizer.Api` | ASP.NET Core Web API that the React app will call. |
| `tools/DocSummarizer.Playground` | Console app for trying prompts and models. |
| `samples/` | Made-up, non-confidential sample documents. |

## Run it on Windows

Prerequisites: .NET 10 SDK, Docker Desktop (WSL 2), Git, a free Gemini API key from Google AI Studio.

1. **Database:** copy `.env.example` to `.env`, set a strong `MSSQL_SA_PASSWORD`, then run:
   ```powershell
   docker compose up -d
   ```
2. **API key (once):**
   ```powershell
   cd tools/DocSummarizer.Playground
   dotnet user-secrets set "Llm:ApiKey" "<your Gemini key>"
   ```
3. **Summarize the sample document:**
   ```powershell
   dotnet run
   ```
   Or pass a file: `dotnet run -- D:\path\to\file.txt`

Provider and model are set in `tools/DocSummarizer.Playground/appsettings.json`. Secrets never go in code or appsettings.

## How the LLM part works (milestone 1)

An LLM takes text in and produces text out. We send two messages: a **system** message with instructions
("summarize for dealers in 5 to 8 bullets, use only the document") and a **user** message with the document.
Everything is measured in **tokens** (about three quarters of a word), which is how limits and cost are counted,
so the Playground prints the token counts for every call.

The app depends only on our `ISummarizer` interface. Behind it, `IChatClient` from Microsoft.Extensions.AI
talks to Gemini through its OpenAI-compatible endpoint. Switching to Groq, Ollama or Claude is a config
and registration change, not an app change.

Hosted models sometimes return 503 (busy) or 429 (rate limit). Wait and retry; automatic retries come with the API.

## Rules

- Only non-confidential sample documents go to free-tier APIs until legal sign-off.
- Keys and passwords live in `dotnet user-secrets` or `.env`, never in Git.
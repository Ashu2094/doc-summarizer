import { useState, type FormEvent } from 'react'
import { api } from '../api/client'
import type { AskResult } from '../api/types'
import { PageRef } from './ContentViews'

interface Exchange { question: string; result?: AskResult; error?: string }

/** Live Q&A: the only part of the dealer page that calls the model. */
export default function AskBox({ documentId }: { documentId: string }) {
  const [question, setQuestion] = useState('')
  const [history, setHistory] = useState<Exchange[]>([])
  const [busy, setBusy] = useState(false)

  async function ask(e: FormEvent) {
    e.preventDefault()
    const q = question.trim()
    if (q.length < 3) return
    setBusy(true)
    setQuestion('')
    try {
      const result = await api.ask(documentId, q)
      setHistory((h) => [{ question: q, result }, ...h])
    } catch (err) {
      const message = (err as Error).message
      setHistory((h) => [{ question: q, error: message.includes('429') || message === '' ? 'Too many questions, wait a minute.' : message }, ...h])
    } finally {
      setBusy(false)
    }
  }

  return (
    <div>
      <form className="ask" onSubmit={ask}>
        <input
          value={question}
          onChange={(e) => setQuestion(e.target.value)}
          placeholder="Ask a question about this document"
          maxLength={500}
        />
        <button type="submit" disabled={busy || question.trim().length < 3}>{busy ? 'Thinking…' : 'Ask'}</button>
      </form>
      {history.map((x, i) => (
        <div key={i} className="exchange">
          <p className="q">{x.question}</p>
          {x.error && <p className="error">{x.error}</p>}
          {x.result && (
            <p className={x.result.covered ? 'a' : 'a notcovered'}>
              {x.result.answer}{' '}
              {x.result.citedPages.map((p) => <PageRef key={p} page={p} />)}
            </p>
          )}
        </div>
      ))}
      <p className="hint">Answers come only from this document. Always check the cited page for anything important.</p>
    </div>
  )
}
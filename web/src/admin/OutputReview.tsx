import { useState } from 'react'
import { api } from '../api/client'
import type { AiOutput, AiOutputKind } from '../api/types'
import { ContentPreview } from '../dealer/ContentViews'

const KIND_LABELS: Record<AiOutputKind, string> = { Summary: 'Summary card', Faq: 'FAQ', KeyDates: 'Key dates' }

interface Props {
  documentId: string
  kind: AiOutputKind
  outputs: AiOutput[] // all outputs of this kind, newest first
  onChanged: () => void
}

/** Review one kind of output: see the latest draft, approve, edit, or reject it. */
export default function OutputReview({ documentId, kind, outputs, onChanged }: Props) {
  const draft = outputs.find((o) => o.status === 'Draft')
  const approved = outputs.find((o) => o.status === 'Approved')
  const [editing, setEditing] = useState(false)
  const [editText, setEditText] = useState('')
  const [error, setError] = useState<string | null>(null)

  async function run(action: () => Promise<unknown>) {
    setError(null)
    try {
      await action()
      setEditing(false)
      onChanged()
    } catch (err) {
      setError((err as Error).message)
    }
  }

  function startEdit() {
    setEditText(JSON.stringify(draft!.content, null, 2))
    setEditing(true)
  }

  function saveAndApprove() {
    let content: unknown
    try {
      content = JSON.parse(editText)
    } catch {
      setError('That is not valid JSON. Check for a missing comma or quote.')
      return
    }
    run(() => api.review(documentId, kind, true, content))
  }

  return (
    <section className="card">
      <div className="row">
        <h3>{KIND_LABELS[kind]}</h3>
        <span className={`badge ${draft ? 'Draft' : approved ? 'Approved' : 'None'}`}>
          {draft ? 'Draft to review' : approved ? 'Approved' : 'Nothing yet'}
        </span>
      </div>

      {draft && !editing && (
        <>
          <ContentPreview kind={kind} content={draft.content} />
          <p className="meta">
            {draft.model} · {draft.promptVersion} · {draft.inputTokens ?? '?'} in / {draft.outputTokens ?? '?'} out tokens
          </p>
          <div className="actions">
            <button onClick={() => run(() => api.review(documentId, kind, true))}>Approve</button>
            <button className="secondary" onClick={startEdit}>Edit</button>
            <button className="danger" onClick={() => run(() => api.reject(documentId, kind))}>Reject</button>
          </div>
        </>
      )}

      {draft && editing && (
        <>
          <textarea value={editText} onChange={(e) => setEditText(e.target.value)} rows={14} spellCheck={false} />
          <div className="actions">
            <button onClick={saveAndApprove}>Save and approve</button>
            <button className="secondary" onClick={() => setEditing(false)}>Cancel</button>
          </div>
        </>
      )}

      {!draft && approved && <ContentPreview kind={kind} content={approved.content} />}
      {error && <p className="error">{error}</p>}
    </section>
  )
}
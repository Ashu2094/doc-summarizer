import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'
import type { AiOutput, AiOutputKind, DocumentDetails, DocumentListItem } from '../api/types'
import OutputReview from './OutputReview'
import UploadForm from './UploadForm'

const KINDS: AiOutputKind[] = ['Summary', 'Faq', 'KeyDates']

export default function AdminPage() {
  const [documents, setDocuments] = useState<DocumentListItem[]>([])
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [details, setDetails] = useState<DocumentDetails | null>(null)
  const [outputs, setOutputs] = useState<AiOutput[]>([])
  const [error, setError] = useState<string | null>(null)

  const loadList = useCallback(() => {
    api.listDocuments().then(setDocuments).catch((e: Error) => setError(e.message))
  }, [])

  const loadSelected = useCallback(() => {
    if (!selectedId) return
    api.getDocument(selectedId).then(setDetails).catch((e: Error) => setError(e.message))
    api.getOutputs(selectedId).then(setOutputs).catch((e: Error) => setError(e.message))
  }, [selectedId])

  useEffect(loadList, [loadList])
  useEffect(loadSelected, [loadSelected])

  // While a document is waiting or processing, check again every 5 seconds.
  useEffect(() => {
    if (details?.status !== 'Uploaded' && details?.status !== 'Processing') return
    const timer = setInterval(() => {
      loadSelected()
      loadList()
    }, 5000)
    return () => clearInterval(timer)
  }, [details?.status, loadSelected, loadList])

  function refresh() {
    loadList()
    loadSelected()
  }

  return (
    <div className="admin">
      <aside>
        <UploadForm onUploaded={(id) => { loadList(); setSelectedId(id) }} />
        <div className="card">
          <h2>Documents</h2>
          {documents.length === 0 && <p className="hint">No documents yet.</p>}
          <ul className="doclist">
            {documents.map((d) => (
              <li key={d.id}>
                <button className={d.id === selectedId ? 'doc selected' : 'doc'} onClick={() => setSelectedId(d.id)}>
                  <span>{d.title}</span>
                  <span className={`badge ${d.status}`}>{d.status}</span>
                </button>
              </li>
            ))}
          </ul>
        </div>
      </aside>

      <section className="detail">
        {error && <p className="error">{error}</p>}
        {!details && <p className="hint">Select a document to review its AI outputs.</p>}
        {details && (
          <>
            <div className="card">
              <div className="row">
                <h2>{details.title}</h2>
                <span className={`badge ${details.status}`}>{details.status}</span>
              </div>
              <p className="meta">
                {details.fileName} · {details.pageCount} pages · {details.documentType}
              </p>
              {details.error && <p className="error">Processing failed: {details.error}</p>}
              <div className="actions">
                <button className="secondary" onClick={refresh}>Refresh</button>
                <button className="secondary" onClick={() => api.reprocess(details.id).then(refresh)}>
                  Re-run AI
                </button>
              </div>
            </div>
            {KINDS.map((kind) => (
              <OutputReview
                key={kind}
                documentId={details.id}
                kind={kind}
                outputs={outputs.filter((o) => o.kind === kind)}
                onChanged={refresh}
              />
            ))}
          </>
        )}
      </section>
    </div>
  )
}
import { useEffect, useState } from 'react'
import { api } from '../api/client'
import type { DealerAiView, DocumentListItem } from '../api/types'
import AskBox from './AskBox'
import { FaqList, KeyDatesList, SummaryCard } from './ContentViews'

/** What a dealer sees: only approved content, read from the database. No model call until they ask a question. */
export default function DealerPage() {
  const [documents, setDocuments] = useState<DocumentListItem[]>([])
  const [selectedId, setSelectedId] = useState<string>('')
  const [view, setView] = useState<DealerAiView | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    // Documents still waiting for their first AI run aren't shown to dealers.
    api.listDocuments()
      .then((all) => setDocuments(all.filter((d) => d.status === 'Published' || d.status === 'InReview')))
      .catch((e: Error) => setError(e.message))
  }, [])

  useEffect(() => {
    if (!selectedId) return
    setView(null)
    api.getApproved(selectedId).then(setView).catch((e: Error) => setError(e.message))
  }, [selectedId])

  const nothingApproved = view && !view.summary && !view.faq && !view.keyDates

  return (
    <div className="dealer">
      <div className="card">
        <select value={selectedId} onChange={(e) => setSelectedId(e.target.value)}>
          <option value="">Choose a document…</option>
          {documents.map((d) => <option key={d.id} value={d.id}>{d.title}</option>)}
        </select>
      </div>
      {error && <p className="error">{error}</p>}
      {nothingApproved && <p className="hint">This document's key points haven't been approved yet.</p>}

      {view && !nothingApproved && (
        <>
          <h1>{view.title}</h1>
          {view.summary && (
            <section className="card"><h2>Key points</h2><SummaryCard summary={view.summary} /></section>
          )}
          {view.keyDates && (
            <section className="card"><h2>Dates and obligations</h2><KeyDatesList keyDates={view.keyDates} /></section>
          )}
          {view.faq && (
            <section className="card"><h2>Frequently asked questions</h2><FaqList faq={view.faq} /></section>
          )}
          <section className="card"><h2>Ask about this document</h2><AskBox documentId={view.documentId} /></section>
        </>
      )}
    </div>
  )
}
import { useState, type FormEvent } from 'react'
import { api } from '../api/client'

export default function UploadForm({ onUploaded }: { onUploaded: (documentId: string) => void }) {
  const [file, setFile] = useState<File | null>(null)
  const [title, setTitle] = useState('')
  const [documentType, setDocumentType] = useState('Bulletin')
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState<string | null>(null)

  async function submit(e: FormEvent) {
    e.preventDefault()
    if (!file) return
    setBusy(true)
    setMessage(null)
    try {
      const result = await api.upload(file, title || file.name, documentType)
      setMessage(
        result.alreadyExisted
          ? 'This file was already uploaded.'
          : `Uploaded: ${result.pageCount} pages` +
              (result.emptyPageCount > 0 ? `, ${result.emptyPageCount} without text (scanned?)` : '') +
              '. AI processing starts within 10 seconds.',
      )
      onUploaded(result.documentId)
      setFile(null)
      setTitle('')
      ;(e.target as HTMLFormElement).reset()
    } catch (err) {
      setMessage((err as Error).message)
    } finally {
      setBusy(false)
    }
  }

  return (
    <form className="card upload" onSubmit={submit}>
      <h2>Upload a document</h2>
      <input type="file" accept="application/pdf" onChange={(e) => setFile(e.target.files?.[0] ?? null)} required />
      <input placeholder="Title" value={title} onChange={(e) => setTitle(e.target.value)} />
      <select value={documentType} onChange={(e) => setDocumentType(e.target.value)}>
        <option>Bulletin</option>
        <option>Policy</option>
        <option>Warranty guide</option>
        <option>Product guide</option>
      </select>
      <button type="submit" disabled={!file || busy}>{busy ? 'Uploading…' : 'Upload'}</button>
      {message && <p className="hint">{message}</p>}
    </form>
  )
}
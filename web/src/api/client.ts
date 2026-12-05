import type {
  AiOutput, AiOutputKind, AskResult, DealerAiView, DocumentDetails, DocumentListItem, UploadResult,
} from './types'

// Every call to the Api goes through here, so errors are handled in one place.
async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`/api${path}`, init)
  if (!response.ok) {
    // Our Api returns plain-text messages for 400/404 and JSON details for validation errors.
    const text = await response.text()
    throw new Error(text || `${response.status} ${response.statusText}`)
  }
  const text = await response.text()
  return (text ? JSON.parse(text) : undefined) as T
}

const json = (body: unknown): RequestInit => ({
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(body),
})

export const api = {
  listDocuments: () => request<DocumentListItem[]>('/documents'),
  getDocument: (id: string) => request<DocumentDetails>(`/documents/${id}`),

  upload: (file: File, title: string, documentType: string) => {
    const form = new FormData()
    form.append('file', file)
    form.append('title', title)
    form.append('documentType', documentType)
    return request<UploadResult>('/documents', { method: 'POST', body: form })
  },

  // Admin
  getOutputs: (id: string) => request<AiOutput[]>(`/documents/${id}/outputs`),
  reprocess: (id: string) => request<void>(`/documents/${id}/process`, { method: 'POST' }),
  review: (id: string, kind: AiOutputKind, approve: boolean, content?: unknown) =>
    request<{ outcome: string }>(`/admin/documents/${id}/ai/${kind}`, { method: 'PUT', ...json({ approve, content }) }),
  reject: (id: string, kind: AiOutputKind) =>
    request<{ outcome: string }>(`/admin/documents/${id}/ai/${kind}/reject`, { method: 'POST' }),

  // Dealer
  getApproved: (id: string) => request<DealerAiView>(`/documents/${id}/ai`),
  ask: (id: string, question: string) =>
    request<AskResult>(`/documents/${id}/ask`, { method: 'POST', ...json({ question }) }),
}
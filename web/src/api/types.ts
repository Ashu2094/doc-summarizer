// The shapes the .NET Api returns. Keep these in sync with the C# records.

export type DocumentStatus = 'Uploaded' | 'Processing' | 'InReview' | 'Published' | 'Failed'
export type AiOutputKind = 'Summary' | 'Faq' | 'KeyDates'
export type AiOutputStatus = 'Draft' | 'Approved' | 'Rejected' | 'Superseded'

export interface DocumentListItem {
  id: string
  title: string
  documentType: string
  status: DocumentStatus
  uploadedAt: string
}

export interface DocumentDetails extends DocumentListItem {
  fileName: string
  uploadedBy: string
  pageCount: number
  error: string | null
}

export interface UploadResult {
  documentId: string
  pageCount: number
  emptyPageCount: number
  alreadyExisted: boolean
}

export interface SummaryContent {
  bullets: { text: string; page: number }[]
  whyThisMatters: string
}

export interface FaqContent {
  items: { question: string; answer: string; page: number }[]
}

export interface KeyDatesContent {
  items: { date: string; action: string; responsibleRole: string | null; amount: string | null; page: number }[]
}

export interface AiOutput {
  id: string
  kind: AiOutputKind
  status: AiOutputStatus
  model: string
  promptVersion: string
  inputTokens: number | null
  outputTokens: number | null
  createdAt: string
  content: SummaryContent | FaqContent | KeyDatesContent
}

export interface DealerAiView {
  documentId: string
  title: string
  summary: SummaryContent | null
  faq: FaqContent | null
  keyDates: KeyDatesContent | null
}

export interface AskResult {
  answer: string
  covered: boolean
  citedPages: number[]
  latencyMs: number
}
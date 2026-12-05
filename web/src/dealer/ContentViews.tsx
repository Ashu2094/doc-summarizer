import type { AiOutputKind, FaqContent, KeyDatesContent, SummaryContent } from '../api/types'

/** A small "p. 3" marker, so every fact shows where it came from. */
export function PageRef({ page }: { page: number }) {
  return <span className="pageref">p. {page}</span>
}

export function SummaryCard({ summary }: { summary: SummaryContent }) {
  return (
    <>
      <ul className="bullets">
        {summary.bullets.map((b, i) => (
          <li key={i}>{b.text} <PageRef page={b.page} /></li>
        ))}
      </ul>
      <p className="why"><strong>Why this matters:</strong> {summary.whyThisMatters}</p>
    </>
  )
}

export function FaqList({ faq }: { faq: FaqContent }) {
  return (
    <div className="faq">
      {faq.items.map((item, i) => (
        <details key={i}>
          <summary>{item.question}</summary>
          <p>{item.answer} <PageRef page={item.page} /></p>
        </details>
      ))}
    </div>
  )
}

/** Downloads a one-day calendar event file (.ics) that Outlook, Google and Apple calendars can open. */
function addToCalendar(date: string, action: string) {
  const day = date.replaceAll('-', '')
  const lines = [
    'BEGIN:VCALENDAR', 'VERSION:2.0', 'PRODID:-//DocSummarizer//EN',
    'BEGIN:VEVENT', `UID:${day}-${crypto.randomUUID()}`, `DTSTART;VALUE=DATE:${day}`,
    `SUMMARY:${action.replace(/[,;\n]/g, ' ')}`, 'END:VEVENT', 'END:VCALENDAR',
  ]
  const url = URL.createObjectURL(new Blob([lines.join('\r\n')], { type: 'text/calendar' }))
  const link = document.createElement('a')
  link.href = url
  link.download = `${date}.ics`
  link.click()
  URL.revokeObjectURL(url)
}

export function KeyDatesList({ keyDates }: { keyDates: KeyDatesContent }) {
  if (keyDates.items.length === 0) return <p className="hint">No dates in this document.</p>
  const sorted = [...keyDates.items].sort((a, b) => a.date.localeCompare(b.date))
  return (
    <table className="dates">
      <thead>
        <tr><th>Date</th><th>What to do</th><th>Who</th><th>Amount</th><th></th></tr>
      </thead>
      <tbody>
        {sorted.map((d, i) => (
          <tr key={i}>
            <td className="nowrap">{d.date}</td>
            <td>{d.action} <PageRef page={d.page} /></td>
            <td>{d.responsibleRole ?? '—'}</td>
            <td>{d.amount ?? '—'}</td>
            <td><button className="secondary" onClick={() => addToCalendar(d.date, d.action)}>Add to calendar</button></td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

/** Used by the admin review screen to show any kind of output. */
export function ContentPreview({ kind, content }: { kind: AiOutputKind; content: unknown }) {
  if (kind === 'Summary') return <SummaryCard summary={content as SummaryContent} />
  if (kind === 'Faq') return <FaqList faq={content as FaqContent} />
  return <KeyDatesList keyDates={content as KeyDatesContent} />
}
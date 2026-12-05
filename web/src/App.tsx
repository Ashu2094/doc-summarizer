import { useState } from 'react'
import AdminPage from './admin/AdminPage'
import DealerPage from './dealer/DealerPage'

type View = 'admin' | 'dealer'

export default function App() {
  const [view, setView] = useState<View>('admin')

  return (
    <div className="app">
      <header className="topbar">
        <strong>Doc Summarizer</strong>
        <nav>
          <button className={view === 'admin' ? 'tab active' : 'tab'} onClick={() => setView('admin')}>
            Admin
          </button>
          <button className={view === 'dealer' ? 'tab active' : 'tab'} onClick={() => setView('dealer')}>
            Dealer view
          </button>
        </nav>
      </header>
      <main>{view === 'admin' ? <AdminPage /> : <DealerPage />}</main>
    </div>
  )
}
import { useMemo, useState } from 'react'
import { useBatchedTransactionFeed } from '../hooks/useBatchedTransactionFeed'
import FilterBar, { type StatusFilter } from '../components/FilterBar'
import TransactionGrid from '../components/TransactionGrid'
import './MonitorPage.css'

function MonitorPage() {
  const { transactions, connectionState } = useBatchedTransactionFeed()
  const [filter, setFilter] = useState<StatusFilter>('All')

  const filteredTransactions = useMemo(
    () => (filter === 'All' ? transactions : transactions.filter((t) => t.status === filter)),
    [transactions, filter],
  )

  return (
    <div className="monitor-page">
      <div className="monitor-page__header">
        <h1>Live Dashboard</h1>
        <span className={`monitor-page__status monitor-page__status--${connectionState.toLowerCase()}`}>
          {connectionState}
        </span>
      </div>
      <FilterBar value={filter} onChange={setFilter} />
      <TransactionGrid transactions={filteredTransactions} />
    </div>
  )
}

export default MonitorPage

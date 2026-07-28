import type { CSSProperties } from 'react'
import type { Transaction } from '../types/transaction'
import StatusBadge from './StatusBadge'
import './TransactionRow.css'

interface TransactionRowProps {
  transaction: Transaction
  style: CSSProperties
  ariaAttributes?: {
    'aria-posinset': number
    'aria-setsize': number
    role: 'listitem'
  }
}

function formatTimestamp(timestamp: string) {
  return new Date(timestamp).toLocaleTimeString()
}

function TransactionRow({ transaction, style, ariaAttributes }: TransactionRowProps) {
  return (
    <div className="transaction-row" style={style} {...ariaAttributes}>
      <span className="transaction-row__id">{transaction.transactionId.slice(0, 8)}</span>
      <span className="transaction-row__amount">
        {transaction.amount.toFixed(2)} {transaction.currency}
      </span>
      <StatusBadge status={transaction.status} />
      <span className="transaction-row__time">{formatTimestamp(transaction.timestamp)}</span>
    </div>
  )
}

export default TransactionRow

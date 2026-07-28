import { List, type RowComponentProps } from 'react-window'
import type { Transaction } from '../types/transaction'
import TransactionRow from './TransactionRow'
import './TransactionGrid.css'

interface RowData {
  transactions: Transaction[]
}

function Row({ ariaAttributes, index, style, transactions }: RowComponentProps<RowData>) {
  return (
    <TransactionRow
      transaction={transactions[index]}
      style={style}
      ariaAttributes={ariaAttributes}
    />
  )
}

function TransactionGrid({ transactions }: { transactions: Transaction[] }) {
  if (transactions.length === 0) {
    return <p className="transaction-grid__empty">No transactions yet.</p>
  }

  return (
    <div className="transaction-grid">
      <div className="transaction-row transaction-row--header">
        <span>ID</span>
        <span>Amount</span>
        <span>Status</span>
        <span>Time</span>
      </div>
      <List
        rowComponent={Row}
        rowCount={transactions.length}
        rowHeight={44}
        rowProps={{ transactions }}
        style={{ flex: 1 }}
      />
    </div>
  )
}

export default TransactionGrid

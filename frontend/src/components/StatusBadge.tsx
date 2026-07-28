import type { TransactionStatus } from '../types/transaction'
import './StatusBadge.css'

function StatusBadge({ status }: { status: TransactionStatus }) {
  return <span className={`status-badge status-badge--${status.toLowerCase()}`}>{status}</span>
}

export default StatusBadge

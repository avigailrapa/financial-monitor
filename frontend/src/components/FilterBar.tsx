import type { TransactionStatus } from '../types/transaction'
import './FilterBar.css'

export type StatusFilter = 'All' | TransactionStatus

const FILTERS: StatusFilter[] = ['All', 'Pending', 'Completed', 'Failed']

interface FilterBarProps {
  value: StatusFilter
  onChange: (value: StatusFilter) => void
}

function FilterBar({ value, onChange }: FilterBarProps) {
  return (
    <div className="filter-bar" role="group" aria-label="Filter transactions by status">
      {FILTERS.map((filter) => (
        <button
          key={filter}
          type="button"
          className={`filter-bar__button ${value === filter ? 'filter-bar__button--active' : ''}`}
          onClick={() => onChange(filter)}
        >
          {filter}
        </button>
      ))}
    </div>
  )
}

export default FilterBar

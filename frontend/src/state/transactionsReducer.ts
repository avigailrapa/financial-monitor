import type { Transaction } from '../types/transaction'

const MAX_TRANSACTIONS = 500

export interface TransactionsState {
  transactions: Transaction[]
}

export type TransactionsAction =
  | { type: 'seed'; transactions: Transaction[] }
  | { type: 'append'; transactions: Transaction[] }

export const initialTransactionsState: TransactionsState = { transactions: [] }

export function transactionsReducer(state: TransactionsState, action: TransactionsAction): TransactionsState {
  switch (action.type) {
    case 'seed':
      return { transactions: action.transactions.slice(0, MAX_TRANSACTIONS) }
    case 'append':
      return { transactions: [...action.transactions, ...state.transactions].slice(0, MAX_TRANSACTIONS) }
  }
}

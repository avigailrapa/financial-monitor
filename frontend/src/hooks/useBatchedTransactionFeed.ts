import { useEffect, useReducer, useRef } from 'react'
import { getTransactions } from '../api/transactionsApi'
import { useTransactionSocket } from './useTransactionSocket'
import { transactionsReducer, initialTransactionsState } from '../state/transactionsReducer'
import type { Transaction } from '../types/transaction'

const FLUSH_INTERVAL_MS = 120

export function useBatchedTransactionFeed() {
  const [state, dispatch] = useReducer(transactionsReducer, initialTransactionsState)
  const pendingRef = useRef<Transaction[]>([])
  const flushTimerRef = useRef<number | null>(null)

  useEffect(() => {
    let cancelled = false
    getTransactions()
      .then((transactions) => {
        if (!cancelled) dispatch({ type: 'seed', transactions })
      })
      .catch((error: unknown) => console.error('Failed to load initial transactions', error))
    return () => {
      cancelled = true
    }
  }, [])

  useEffect(() => {
    return () => {
      if (flushTimerRef.current !== null) {
        window.clearTimeout(flushTimerRef.current)
      }
    }
  }, [])

  const connectionState = useTransactionSocket((transaction) => {
    pendingRef.current.push(transaction)
    if (flushTimerRef.current === null) {
      flushTimerRef.current = window.setTimeout(() => {
        const batch = pendingRef.current.toReversed()
        pendingRef.current = []
        flushTimerRef.current = null
        dispatch({ type: 'append', transactions: batch })
      }, FLUSH_INTERVAL_MS)
    }
  })

  return { transactions: state.transactions, connectionState }
}

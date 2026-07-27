import type { Transaction } from '../types/transaction'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL

export interface CreateTransactionPayload {
  amount: number
  currency: string
  status: Transaction['status']
}

export async function postTransaction(payload: CreateTransactionPayload): Promise<Transaction> {
  const response = await fetch(`${API_BASE_URL}/api/transactions`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  })

  if (!response.ok) {
    throw new Error(`Failed to create transaction: ${response.status}`)
  }

  return response.json()
}

export async function getTransactions(): Promise<Transaction[]> {
  const response = await fetch(`${API_BASE_URL}/api/transactions`)

  if (!response.ok) {
    throw new Error(`Failed to fetch transactions: ${response.status}`)
  }

  return response.json()
}
